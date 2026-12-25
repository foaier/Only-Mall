using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Application.JavaCompat.Security.security.component;
using OnlyMall.Application.JavaCompat.Security.security.util;

namespace OnlyMall.Application.JavaCompat.Admin.config;

public sealed class MallSecurityConfig(UmsAdminService adminService, UmsResourceService resourceService) : DynamicSecurityService
{
    public Func<string, UserDetails> userDetailsService() => adminService.loadUserByUsername;
    public DynamicSecurityService dynamicSecurityService() => this;

    public IDictionary<string, string> loadDataSource()
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var resource in resourceService.listAll())
            result[resource.getUrl()!] = $"{resource.getId()}:{resource.getName()}";
        return result;
    }
}
