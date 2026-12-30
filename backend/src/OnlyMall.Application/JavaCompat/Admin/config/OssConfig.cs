using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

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
        if (uri.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || "<>\"{}|\\^`".Contains(c)) ||
            Regex.IsMatch(uri, "%(?![a-fA-F0-9]{2})", RegexOptions.CultureInvariant)) return false;
        var match = Regex.Match(uri,
            @"\A[A-Za-z][A-Za-z0-9+.-]*://(?:[^/?#@\[\]]*@)?(?<host>[A-Za-z0-9.-]+)(?::(?<port>[0-9]*))?(?:/[^?#\[\]]*)?(?:\?[^#]*)?(?:#[^#]*)?\z",
            RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
        if (!match.Success) return false;
        var port = match.Groups["port"].Value;
        if (port.Length != 0 && !int.TryParse(port, NumberStyles.None, CultureInfo.InvariantCulture, out _)) return false;
        var host = match.Groups["host"].Value;
        var trailingDot = host.EndsWith('.');
        var labels = (trailingDot ? host[..^1] : host).Split('.');
        if (labels.Any(label => label.Length == 0 || label[0] == '-' || label[^1] == '-')) return false;
        if (labels.Length == 1 || char.IsAsciiLetter(labels[^1][0])) return true;
        return !trailingDot && labels.Length == 4 &&
            labels.All(label => byte.TryParse(label, NumberStyles.None, CultureInfo.InvariantCulture, out _));
    }
}
public sealed record OssClientSettings(string endpoint, string accessKeyId, string accessKeySecret);
