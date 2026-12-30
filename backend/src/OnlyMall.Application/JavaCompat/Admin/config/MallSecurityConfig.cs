using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Application.JavaCompat.Security.security.component;
using OnlyMall.Application.JavaCompat.Security.security.util;

namespace OnlyMall.Application.JavaCompat.Admin.config;

public sealed class MallSecurityConfig(UmsAdminService adminService, UmsResourceService resourceService)
{
    public Func<string, UserDetails> userDetailsService() => username => adminService.loadUserByUsername(username);
    public DynamicSecurityService dynamicSecurityService() => new ResourceProvider(resourceService);

    private sealed class ResourceProvider(UmsResourceService resourceService) : DynamicSecurityService
    {
        public IDictionary<string, string> loadDataSource()
        {
            var result = new System.Collections.Concurrent.ConcurrentDictionary<string, string>(StringComparer.Ordinal);
            foreach (var resource in resourceService.listAll())
            {
                var key = resource.getUrl() ?? throw new NullReferenceException();
                result[key] = (resource.getId()?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "null")
                    + ":" + (resource.getName() ?? "null");
            }
            return result;
        }
    }
}
