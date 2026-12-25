using Microsoft.Extensions.Configuration;
namespace OnlyMall.Application.JavaCompat.Admin.config;
public sealed class OssConfig(IConfiguration configuration)
{
    public OssClientSettings ossClient() => new(
        configuration["aliyun:oss:endpoint"]!,
        configuration["aliyun:oss:accessKeyId"]!,
        configuration["aliyun:oss:accessKeySecret"]!);
}
public sealed record OssClientSettings(string endpoint, string accessKeyId, string accessKeySecret);
