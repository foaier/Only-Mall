using Microsoft.Extensions.Configuration;
using OnlyMall.Shared.Config;

namespace OnlyMall.Application.JavaCompat.Admin.config;
public sealed class OssConfig(IConfiguration configuration)
{
    public OssClientSettings ossClient()
    {
        var id = configuration["aliyun:oss:accessKeyId"];
        var text = configuration["aliyun:oss:accessKeySecret"];
        // The SDK creates its credentials provider before parsing the endpoint.
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(text))
            throw new System.Security.Authentication.InvalidCredentialException("Missing OSS credentials.");
        var endpoint = configuration["aliyun:oss:endpoint"];
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!ValidEndpoint(endpoint)) throw new ArgumentException("Invalid OSS endpoint.", nameof(endpoint));
        // OssServiceImpl uses the original @Value, even when it contains a scheme or path.
        return new OssClientSettings(endpoint, id, text);
    }

    // OSSClient checks the host returned by java.net.URI. System.Uri accepts
    // extra whitespace, IDNs and underscores, and limits ports to 16 bits.
    private static bool ValidEndpoint(string endpoint)
    {
        var uri = endpoint.Contains("://", StringComparison.Ordinal) ? endpoint : "http://" + endpoint;
        return JavaServerUri.TryParse(uri, out var host, out _) && host[0] != '[';
    }
}
public sealed record OssClientSettings(string endpoint, string accessKeyId, string accessKeySecret);
