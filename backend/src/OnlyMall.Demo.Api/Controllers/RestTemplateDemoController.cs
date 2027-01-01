using OnlyMall.Shared.Log;
using Microsoft.AspNetCore.Mvc;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Serialization;
using System.Net.Http.Headers;
using OnlyMall.Shared.Web;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace OnlyMall.Demo.Api.Controllers;

[ApiController]
[Route("template")]
public sealed class RestTemplateDemoController(IConfiguration configuration, OnlyMall.Application.JavaCompat.Demo.demo.config.RestTemplateConfig restTemplateConfig) : ControllerBase
{
    [HttpGet("get/{id}")]
    [OperationSummary("getForEntity url")]
    public Task<ActionResult<JsonElement>> getForEntity(long? id) => get(id);
    [HttpGet("get2/{id}")]
    [OperationSummary("getForEntity params")]
    public Task<ActionResult<JsonElement>> getForEntity2(long? id) => get(id, named: true);
    [HttpGet("get3/{id}")]
    [OperationSummary("getForEntity Uri")]
    public Task<ActionResult<JsonElement>> getForEntity3(long? id) => get(id);
    [HttpGet("get4/{id}")]
    [OperationSummary("getForObject url")]
    public Task<ActionResult<JsonElement>> getForObject(long? id) => get(id);

    [HttpPost("post")]
    [OperationSummary("postForEntity jsonBody")]
    public Task<ActionResult<JsonElement>> postForEntity([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsBrand brand) => post("/brand/create", brand);
    [HttpPost("post2")]
    [OperationSummary("postForEntity jsonBody")]
    public Task<ActionResult<JsonElement>> postForObject([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsBrand brand) => post("/brand/create", brand);

    [HttpPost("post3")]
    [OperationSummary("postForEntity form")]
    public async Task<ActionResult<JsonElement>> postForEntity3([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string name)
    {
        var encoded = name is null ? "name" : "name=" + JavaPaymentEncoding.FormEncode(name, "UTF-8");
        using var form = new ByteArrayContent(Encoding.ASCII.GetBytes(encoded));
        form.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
        return await send(HttpMethod.Post, "/productAttribute/category/create", form);
    }

    private Task<ActionResult<JsonElement>> get(long? id, bool named = false) =>
        send(HttpMethod.Get, "/brand/{id}", id: id?.ToString(CultureInfo.InvariantCulture) ?? (named ? "null" : ""), named: named);

    private async Task<ActionResult<JsonElement>> post(string path, PmsBrand brand)
    {
        using HttpContent content = brand is null
            ? new ByteArrayContent([])
            : new JacksonBody(JsonSerializer.SerializeToUtf8Bytes(brand, RequestJson));
        content.Headers.ContentType = new MediaTypeHeaderValue(brand is null ? "application/x-www-form-urlencoded" : "application/json");
        return await send(HttpMethod.Post, path, content);
    }

    private static readonly JsonSerializerOptions RequestJson = new()
    {
        Converters = { new JacksonString() }
    };

    // Jackson does not supply a length. URLConnection's default 4096-byte
    // chunk includes both CRLFs and three hex digits, leaving 4089 data bytes.
    private sealed class JacksonBody(byte[] bytes) : HttpContent
    {
        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }

        protected override Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context) =>
            SerializeToStreamAsync(stream, context, CancellationToken.None);

        protected override async Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context,
            CancellationToken cancellationToken)
        {
            const int size = 4089;
            for (int start = 0; start < bytes.Length; start += size)
                await stream.WriteAsync(bytes.AsMemory(start, Math.Min(size, bytes.Length - start)), cancellationToken);
        }
    }

    // Jackson writes BMP text directly (including line separators) and
    // encodes each surrogate separately in the UTF-8 request body.
    private sealed class JacksonString : System.Text.Json.Serialization.JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) => reader.GetString();

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            var output = new StringBuilder(value.Length + 2).Append('"');
            foreach (var unit in value)
            {
                switch (unit)
                {
                    case '"': case '\\': output.Append('\\').Append(unit); break;
                    case '\b': output.Append(@"\b"); break;
                    case '\f': output.Append(@"\f"); break;
                    case '\n': output.Append(@"\n"); break;
                    case '\r': output.Append(@"\r"); break;
                    case '\t': output.Append(@"\t"); break;
                    default:
                        if (unit < ' ' || char.IsSurrogate(unit))
                            output.Append(@"\u").Append(((int)unit).ToString("X4", CultureInfo.InvariantCulture));
                        else output.Append(unit);
                        break;
                }
            }
            writer.WriteRawValue(output.Append('"').ToString());
        }
    }

    private static readonly Regex TemplateVariable = new(@"\{([^/]+?)\}", RegexOptions.NonBacktracking);

    // The original controller concatenates the configured prefix and the
    // endpoint before Spring separates the path, query parameters and fragment.
    private static Uri AdminTarget(Uri host, string path, string? id, bool named)
    {
        var original = host.OriginalString;
        var start = original.IndexOfAny(['/', '?', '#'], original.IndexOf("://", StringComparison.Ordinal) + 3);
        var suffix = (start < 0 ? "" : original[start..]) + path;
        var fragment = suffix.IndexOf('#');
        var anchor = fragment < 0 ? "" : suffix[(fragment + 1)..];
        if (fragment >= 0) suffix = suffix[..fragment];
        var query = suffix.IndexOf('?');
        var target = new StringBuilder(host.GetLeftPart(UriPartial.Authority));
        var resource = query < 0 ? suffix : suffix[..query];
        // Spring checks %HH and %uHHHH in the path before expanding it.
        // The query parser instead treats '%' as text to encode.
        for (int i = 0; i < resource.Length; i++)
        {
            if (resource[i] != '%') continue;
            var units = i + 1 < resource.Length && resource[i + 1] == 'u' ? 4 : 2;
            if (units == 4) i++;
            for (int j = 0; j < units; j++)
                if (++i >= resource.Length || !char.IsAsciiHexDigit(resource[i])) throw new UriFormatException("Bad path");
        }
        resource = Expand(resource);
        Append(resource.Length == 0 ? "/" : resource, false);
        if (query >= 0)
        {
            // Spring matches the first nonempty name in each field and groups
            // all values for that name before expanding template variables.
            var fields = suffix[(query + 1)..].Split('&', StringSplitOptions.RemoveEmptyEntries)
                .Select(item => item.TrimStart('=')).Where(item => item.Length != 0)
                .Select(item => item.Split('=', 2)).GroupBy(pair => pair[0], StringComparer.Ordinal);
            char separator = '?';
            foreach (var group in fields)
            {
                var name = Expand(group.Key);
                foreach (var field in group)
                {
                    target.Append(separator);
                    separator = '&';
                    Append(name, true);
                    if (field.Length == 1) continue;
                    target.Append('=');
                    Append(Expand(field[1]), true);
                }
            }
        }
        // Expansion can fail even though the fragment never reaches the server.
        _ = Expand(anchor);
        // URLConnection preserves dot segments in the configured prefix.
        // Only retain them after encoding the full target above. The authority
        // comes from the configured base URI and the only variable is a Long.
        if (resource.Split('/').Any(segment => segment is "." or ".."))
            return new Uri(target.ToString(), new UriCreationOptions { DangerousDisablePathAndQueryCanonicalization = true });
        return new Uri(target.ToString(), UriKind.Absolute);

        string Expand(string value)
        {
            if (!value.Contains('{')) return value;
            // Spring ignores nested quantifiers in variable constraints.
            if (value.Contains(':'))
            {
                var cleaned = new StringBuilder(value.Length);
                int level = 0;
                foreach (var c in value)
                {
                    if (c == '{') level++;
                    if (c == '}') level--;
                    if (level < 1 || (level == 1 && c != '}')) cleaned.Append(c);
                }
                value = cleaned.ToString();
            }
            return TemplateVariable.Replace(value, match =>
            {
                var name = match.Groups[1].Value.Split(':', 2)[0];
                // Only getForEntity2 passes a Map. Positional values are consumed once.
                if (named && name != "id") throw new ArgumentException($"Map has no value for '{name}'");
                var replacement = id ?? throw new ArgumentException($"Not enough variable values available to expand '{name}'");
                if (!named) id = null;
                return replacement;
            });
        }

        void Append(string value, bool parameter)
        {
            var slash = false;
            foreach (var part in JavaJsonString.Utf8Bytes(value))
            {
                var c = (char)part;
                if (!parameter && slash && c == '/') continue;
                slash = c == '/';
                if (char.IsAsciiLetterOrDigit(c) || "-._~!$'()*+,;:@/".Contains(c) ||
                    (parameter ? c == '?' : c is '&' or '='))
                    target.Append(c);
                else
                    target.Append('%').Append(part.ToString("X2", CultureInfo.InvariantCulture));
            }
        }
    }

    private static async Task<HttpResponseMessage> Exchange(HttpClient client, HttpMethod method, Uri target, HttpContent? body)
    {
        // RestTemplate's default request factory follows GET responses via
        // HttpURLConnection. In particular it does not replay POST bodies.
        for (int redirects = 0; ; redirects++)
        {
            using var request = new HttpRequestMessage(method, target) { Content = body };
            request.Headers.Accept.ParseAdd("application/json, application/yaml, application/*+json");
            request.Headers.Connection.Add("keep-alive");
            request.Headers.UserAgent.ParseAdd("Java/17.0.21.1");
            var response = await client.SendAsync(request);
            if (method != HttpMethod.Get || (int)response.StatusCode is not (300 or 301 or 302 or 303 or 307)
                || JavaUrlConnection.Redirect(target, response.Headers.Location) is not { } next) return response;
            response.Dispose();
            if (redirects >= 19) throw new HttpRequestException("Server redirected too many times (20)");
            target = next;
        }
    }

    private async Task<ActionResult<JsonElement>> send(HttpMethod method, string path, HttpContent? body = null,
        string? id = null, bool named = false)
    {
        using var client = createClient();
        var target = AdminTarget(client.BaseAddress!, path, id, named);
        using var response = await Exchange(client, method, target, body);
        // DefaultResponseErrorHandler classifies only 4xx and 5xx as errors.
        if ((int)response.StatusCode is >= 400 and < 600) response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync();
        if (bytes.Length == 0 || response.StatusCode is System.Net.HttpStatusCode.NoContent or System.Net.HttpStatusCode.NotModified)
            return new EmptyResult();

        var contentType = response.Content.Headers.ContentType ??
            throw new InvalidDataException("Missing upstream media type.");
        var media = contentType.MediaType?.ToLowerInvariant();
        var yaml = media == JavaYamlFormatter.MediaType;
        if (!yaml && media != "application/json" &&
            !(media?.StartsWith("application/", StringComparison.Ordinal) == true && media.EndsWith("+json", StringComparison.Ordinal)))
            throw new InvalidDataException("No RestTemplate converter for the upstream media type.");
        var result = JavaRestTemplateResponse.Read(HttpContext, bytes, contentType.ToString(), yaml);
        return result.HasValue ? result.Value : new EmptyResult();
    }

    private HttpClient createClient()
    {
        var client = restTemplateConfig.restTemplate();
        if (client.BaseAddress is null)
        {
            var host = configuration["host:mall:admin"];
            if (string.IsNullOrWhiteSpace(host)) throw new InvalidOperationException("配置项 host.mall.admin 未设置");
            client.BaseAddress = new Uri(host, UriKind.Absolute);
        }
        return client;
    }
}
