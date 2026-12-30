using Amazon.Runtime;
using Amazon.S3;
using System.Text;
using System.Xml.Linq;
using Minio;
using Minio.DataModel.Args;
using OnlyMall.Infrastructure.Web;
using System.Text.RegularExpressions;

namespace OnlyMall.Admin.Api.Storage;

/// <summary>One controller invocation. Use the configured MinIO endpoint
/// for every operation, including the S3 uploads with Java's part size.</summary>
internal sealed class JavaMinioClient(string endpoint, string bucketName, string accessKey, string secretKey)
{
    private const int PartSize = 5 * 1024 * 1024;
    private static readonly byte[] EmptyChecksum = System.Security.Cryptography.MD5.HashData(Array.Empty<byte>());
    private static readonly string Agent = JavaUserAgent();

    private static string JavaUserAgent()
    {
        var os = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) ? "Windows 11"
            : OperatingSystem.IsWindows() ? "Windows 10" : OperatingSystem.IsMacOS() ? "Mac OS X" : "Linux";
        var architecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture switch
        {
            System.Runtime.InteropServices.Architecture.X64 => "amd64",
            System.Runtime.InteropServices.Architecture.Arm64 => "aarch64",
            _ => System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant()
        };
        return $"MinIO ({os}; {architecture}) minio-java/8.6.0";
    }

    // OkHttp requires adjacent type/subtype tokens and name=value pairs.
    // It permits empty sections after a semicolon, including a final one.
    private const string Token = @"[-a-zA-Z0-9!#$%&'*+.^_`{|}~]+";
    private static readonly Regex Media = new(
        $"""\A{Token}/{Token}(?:;[ \t]*(?:{Token}=(?:{Token}|"[^"\r\n]*"))?)*\z""",
        RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private readonly UploadHeaders headers = new(new BasicAWSCredentials(accessKey, secretKey));

    // MinIO Java 8.6.0 sets all three OkHttp timeouts to five minutes.
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromMinutes(5);
    private const string DefaultRegion = "us-east-1";

    private static HttpClient Client(UploadHeaders handler)
        => new(handler) { Timeout = Timeout.InfiniteTimeSpan };

    private IMinioClient Open(string region)
    {
        headers.Region = region;
        return new MinioClient().WithEndpoint(new Uri(endpoint)).WithCredentials(accessKey, secretKey)
            .WithRegion(region).WithHttpClient(Client(headers), disposeHttpClient: true).Build();
    }

    public async Task<(IMinioClient Client, bool Missing)> OpenForUploadAsync(CancellationToken token)
    {
        try { return (Open(await BucketRegion(token)), false); }
        catch (AmazonS3Exception error) when (error.ErrorCode == "NoSuchBucket")
        {
            // The Java location query already answered bucketExists. Do not send a second HEAD.
            return (Open(DefaultRegion), true);
        }
    }

    public async Task PutAsync(IMinioClient client, string objectName, IFormFile file, CancellationToken token)
    {
        if (file.ContentType is not { } mime || !Media.IsMatch(mime)) throw new InvalidDataException("Invalid content type");
        await using var stream = file.OpenReadStream();
        if (file.Length >= PartSize)
        {
            await UploadWithJavaPartSize(client.Config.HttpClient, objectName, mime, stream, file.Length, token);
            return;
        }

        if (file.Length == 0) headers.MediaType = mime;
        await client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(file.Length)
            .WithContentType(mime), token);
    }

    public async Task DeleteAsync(string objectName, CancellationToken token)
    {
        // A missing bucket aborts deletion during region lookup.
        var region = await BucketRegion(token);
        // Java rejects an empty key but accepts keys consisting of spaces.
        if (string.IsNullOrWhiteSpace(objectName))
        {
            using var s3 = S3Client(region);
            await s3.DeleteObjectAsync(bucketName, objectName, token);
            return;
        }

        using var client = Open(region);
        await client.RemoveObjectAsync(new RemoveObjectArgs().WithBucket(bucketName).WithObject(objectName)
            .WithHeaders(new Dictionary<string, string> { ["Content-MD5"] = Convert.ToBase64String(EmptyChecksum) }), token);
    }

    // The .NET clients may reformat MIME parameters or send the same header
    // twice for an empty PUT. Retain the validated, original metadata on the
    // object request only, never on bucket creation or individual part uploads.
    private sealed class UploadHeaders(BasicAWSCredentials credentials)
        : DelegatingHandler(JavaHttpTransport.CreateMinioHandler(OperationTimeout))
    {
        public string? MediaType { get; set; }
        public string Region { get; set; } = DefaultRegion;

        // Both .NET SDKs append a slash to a bucket-only path. Java sends
        // /bucket and signs the checksum, plus application/json for a policy.
        // Use the SDK signer on the final path, query, metadata and payload.
        private async Task PrepareBucketAsync(HttpRequestMessage request, CancellationToken token)
        {
            var uri = request.RequestUri!;
            var query = uri.Query is "?location" or "?policy" ? uri.Query + "=" : uri.Query;
            var target = new Uri(uri.GetLeftPart(UriPartial.Path).TrimEnd('/') + query);
            var policy = query == "?policy=";
            request.RequestUri = target;
            request.Content ??= new ByteArrayContent([]);
            var bytes = await request.Content.ReadAsByteArrayAsync(token);
            var digest = bytes.Length == 0 ? EmptyChecksum : System.Security.Cryptography.MD5.HashData(bytes);
            request.Content.Headers.ContentMD5 = digest;
            request.Content.Headers.ContentType = policy ? new("application/json")
                : request.Method == HttpMethod.Put ? new("application/octet-stream") : null;
            await SignAsync(request, bytes, digest, policy ? "application/json" : null, token);
        }

        public async Task SignAsync(HttpRequestMessage request, byte[] bytes, byte[]? digest, string? mime,
            CancellationToken token)
        {
            var input = new Amazon.Runtime.Signing.AWSSigningRequest
            {
                HttpMethod = request.Method,
                RequestUri = request.RequestUri!,
                Content = bytes
            };
            if (digest is not null) input.Headers["Content-MD5"] = Convert.ToBase64String(digest);
            if (mime is not null) input.Headers["Content-Type"] = mime;
            var result = await Amazon.Runtime.Signing.AWSSigV4Signer.SignAsync(input, new()
            {
                Credentials = credentials,
                Region = Amazon.RegionEndpoint.GetBySystemName(Region),
                Service = "s3",
                SignPayload = true
            }, token);
            foreach (var header in result.Headers)
            {
                request.Headers.Remove(header.Key);
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var query = request.RequestUri!.Query;
            var uri = request.RequestUri!;
            if (uri.AbsolutePath.TrimEnd('/').LastIndexOf('/') == 0 &&
                (request.Method == HttpMethod.Head || request.Method == HttpMethod.Get || request.Method == HttpMethod.Put))
            {
                await PrepareBucketAsync(request, cancellationToken);
            }
            else if (request.Method == HttpMethod.Delete && query.Length == 0)
            {
                // The HTTP adapter drops the signed checksum of an empty DELETE.
                request.Content ??= new ByteArrayContent([]);
                request.Content.Headers.ContentMD5 = EmptyChecksum;
                request.Content.Headers.ContentType = null;
            }
            request.Headers.Remove("amz-sdk-invocation-id");
            request.Headers.Remove("amz-sdk-request");
            request.Headers.AcceptEncoding.Clear();
            request.Headers.AcceptEncoding.ParseAdd("identity");
            request.Headers.Connection.Clear();
            request.Headers.Connection.Add("Keep-Alive");
            request.Headers.UserAgent.Clear();
            request.Headers.TryAddWithoutValidation("User-Agent", Agent);
            if (MediaType != null && request.Content is { } content &&
                ((request.Method == HttpMethod.Put && query.Length == 0)
                 || (request.Method == HttpMethod.Post && query is "?uploads" or "?uploads=")))
            {
                content.Headers.Remove("Content-Type");
                content.Headers.TryAddWithoutValidation("Content-Type", MediaType);
            }
            var response = await base.SendAsync(request, cancellationToken);
            if (request.Method == HttpMethod.Put && response.IsSuccessStatusCode &&
                uri.AbsolutePath.TrimEnd('/').LastIndexOf('/') > 0 && !response.Headers.Contains("ETag"))
            {
                response.Dispose();
                throw new InvalidDataException("Missing object ETag.");
            }
            return response;
        }
    }

    private sealed class UploadFactory(BasicAWSCredentials credentials, string region) : Amazon.Runtime.HttpClientFactory
    {
        public override HttpClient CreateHttpClient(Amazon.Runtime.IClientConfig config)
            => Client(new UploadHeaders(credentials) { Region = region });
        public override bool UseSDKHttpClientCaching(Amazon.Runtime.IClientConfig config) => false;
        public override bool DisposeHttpClientsAfterUse(Amazon.Runtime.IClientConfig config) => true;
    }

    // The Java SDK resolves the bucket location before issuing a request.
    // The .NET MinIO cache otherwise returns us-east-1 for regional servers.
    private async Task<string> BucketRegion(CancellationToken token)
    {
        using var lookup = S3Client(DefaultRegion);
        var result = await lookup.GetBucketLocationAsync(bucketName, token);
        var region = result.Location?.Value;
        return string.IsNullOrEmpty(region) ? DefaultRegion : region;
    }

    private AmazonS3Client S3Client(string region)
    {
        var config = new AmazonS3Config
        {
            ServiceURL = endpoint,
            AuthenticationRegion = region,
            ForcePathStyle = true,
            MaxErrorRetry = 0,
            HttpClientFactory = new UploadFactory(new BasicAWSCredentials(accessKey, secretKey), region),
            RequestChecksumCalculation = Amazon.Runtime.RequestChecksumCalculation.WHEN_REQUIRED
        };
        var client = new AmazonS3Client(accessKey, secretKey, config);
        client.BeforeRequestEvent += static (_, args) =>
        {
            if (args is not Amazon.Runtime.WebServiceRequestEventArgs request) return;
            if (request.Request is Amazon.S3.Model.DeleteObjectRequest)
                request.Headers["Content-MD5"] = Convert.ToBase64String(EmptyChecksum);
        };
        return client;
    }

    // Java performs a single PUT through exactly 5 MiB, then sequential PUTs
    // with the original object MIME sent only when starting the upload. AWS
    // TransferUtility also changes the encoding, signed headers and completion XML.
    private async Task UploadWithJavaPartSize(HttpClient http, string key, string mime, Stream body, long length,
        CancellationToken token)
    {
        var path = string.Join("/", key.Split('/').Select(Uri.EscapeDataString));
        var target = endpoint.TrimEnd('/') + "/" + bucketName + "/" + path;
        var buffer = new byte[PartSize];
        if (length == PartSize)
        {
            await body.ReadExactlyAsync(buffer, token);
            await SendPartAsync(http, HttpMethod.Put, target, buffer, mime, token);
            return;
        }

        var initial = await SendPartAsync(http, HttpMethod.Post, target + "?uploads=", [], mime, token);
        var root = ReadResult(initial);
        var uploadId = Field("UploadId");
        if (string.IsNullOrEmpty(uploadId) || string.IsNullOrEmpty(Field("Bucket")) || string.IsNullOrEmpty(Field("Key")))
            throw new InvalidDataException("Invalid multipart upload result.");

        var session = target + "?uploadId=" + Uri.EscapeDataString(uploadId);
        try
        {
            XNamespace ns = "http://s3.amazonaws.com/doc/2006-03-01/";
            var completion = new XElement(ns + "CompleteMultipartUpload");
            for (var part = 1; length > 0; part++)
            {
                if (length < buffer.Length) buffer = new byte[(int)length];
                await body.ReadExactlyAsync(buffer, token);
                var uri = session + "&partNumber=" + part.ToString(System.Globalization.CultureInfo.InvariantCulture);
                var tag = await SendPartAsync(http, HttpMethod.Put, uri, buffer, null, token);
                completion.Add(new XElement(ns + "Part", new XElement(ns + "PartNumber", part), new XElement(ns + "ETag", tag)));
                length -= buffer.Length;
            }

            var xml = Encoding.UTF8.GetBytes(completion.ToString(SaveOptions.DisableFormatting));
            var result = await SendPartAsync(http, HttpMethod.Post, session, xml, null, token);
            // S3 can return a successful HTTP status containing an error document.
            // MinIO Java accepts an empty or unparseable success body.
            if (ReadResult(result)?.Name.LocalName == "Error")
                throw new InvalidDataException("Multipart upload completion failed.");
        }
        catch
        {
            try { await SendPartAsync(http, HttpMethod.Delete, session, [], null, CancellationToken.None); }
            catch (Exception) { /* Retain the initial upload error if cleanup also fails. */ }
            throw;
        }

        string? Field(string name) => root?.Elements().FirstOrDefault(child => child.Name.LocalName == name)?.Value;
    }

    private static XElement? ReadResult(string xml)
    {
        if (string.IsNullOrWhiteSpace(xml)) return null;
        try
        {
            using var input = new StringReader(xml);
            using var reader = System.Xml.XmlReader.Create(input, new System.Xml.XmlReaderSettings
            {
                DtdProcessing = System.Xml.DtdProcessing.Prohibit, XmlResolver = null
            });
            return XDocument.Load(reader).Root;
        }
        catch (System.Xml.XmlException) { return null; }
    }

    private async Task<string> SendPartAsync(HttpClient http, HttpMethod method, string uri,
        byte[] bytes, string? mime, CancellationToken token)
    {
        using var request = new HttpRequestMessage(method, uri) { Content = new ByteArrayContent(bytes) };
        if (method != HttpMethod.Delete)
            request.Content.Headers.TryAddWithoutValidation("Content-Type", mime ?? "application/octet-stream");
        // The Java client signs Content-Type only on object creation. Its
        // request-body adapter supplies the default octet stream type later.
        var digest = method == HttpMethod.Put ? null :
            bytes.Length == 0 ? EmptyChecksum : System.Security.Cryptography.MD5.HashData(bytes);
        request.Content.Headers.ContentMD5 = digest;
        await headers.SignAsync(request, bytes, digest, mime, token);
        using var response = await http.SendAsync(request, token);
        response.EnsureSuccessStatusCode();
        return method == HttpMethod.Put
            ? ReadEntityTag(response)
            : await response.Content.ReadAsStringAsync(token);
    }

    private static string ReadEntityTag(HttpResponseMessage response)
    {
        if (!response.Headers.NonValidated.TryGetValues("ETag", out var tags))
            throw new InvalidDataException("Missing object ETag.");
        return tags.First().Replace("\"", string.Empty, StringComparison.Ordinal);
    }
}
