using OnlyMall.Application.JavaCompat.Security.security.util;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.bo;

public sealed class AdminUserDetails : UserDetails
{
    private readonly UmsAdmin umsAdmin;
    private readonly List<UmsResource> resourceList;

    public AdminUserDetails(UmsAdmin umsAdmin, List<UmsResource> resourceList)
    {
        this.umsAdmin = umsAdmin;
        this.resourceList = resourceList;
    }

    public IReadOnlyCollection<string> getAuthorities()
    {
        var resources = resourceList is CachedResourceList cached
            ? cached.Items.Cast<UmsResource>()
            : resourceList;
        return resources.Select(resource => $"{resource.getId()?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "null"}:{resource.getName() ?? "null"}").ToList();
    }
    public string? getPassword() => umsAdmin.getPassword();
    public string? getUsername() => umsAdmin.getUsername();
    public bool isAccountNonExpired() => true;
    public bool isAccountNonLocked() => true;
    public bool isCredentialsNonExpired() => true;
    public bool isEnabled() => umsAdmin.getStatus()!.Value == 1;
}
