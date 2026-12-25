using Microsoft.AspNetCore.Cors.Infrastructure;
namespace OnlyMall.Application.JavaCompat.Admin.config;

public sealed class GlobalCorsConfig
{
    public Action<CorsPolicyBuilder> corsFilter() => policy => policy
        .SetIsOriginAllowed(_ => true)
        .AllowCredentials()
        .AllowAnyHeader()
        .AllowAnyMethod();
}
