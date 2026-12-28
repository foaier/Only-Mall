using System.Text.Json.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class BucketPolicyConfigDto
{
    [JsonPropertyName("Version")] public string? Version { get; set; }
    [JsonPropertyName("Statement")] public List<BucketPolicyStatement>? Statement { get; set; }

    public sealed class BucketPolicyStatement
    {
        [JsonPropertyName("Effect")] public string? Effect { get; set; }
        [JsonPropertyName("Principal")] public string? Principal { get; set; }
        [JsonPropertyName("Action")] public string? Action { get; set; }
        [JsonPropertyName("Resource")] public string? Resource { get; set; }
    }
}
