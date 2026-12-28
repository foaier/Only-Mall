namespace OnlyMall.Application.JavaCompat.Admin.config;

public sealed class SpringDocConfig
{
    public const string SECURITY_SCHEME_NAME = "Authorization";
    public sealed record OpenApiInfo(string title, string description, string version, string licenseName, string licenseUrl, string externalDescription, string externalUrl);
    public OpenApiInfo mallAdminOpenAPI() => new("mall后台系统", "mall后台相关接口文档", "v1.0.0", "Apache 2.0", "https://github.com/macrozheng/mall-learning", "SpringBoot实战电商项目mall（60K+Star）全套文档", "http://www.macrozheng.com");
    public void addViewControllers(IDictionary<string, string> registry)
        => registry.Add("/swagger-ui/", "/swagger-ui/index.html");
}
