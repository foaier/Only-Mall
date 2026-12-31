using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsAdminCacheService
{
    void delAdmin(long? adminId);
    void delResourceList(long? adminId);
    void delResourceListByRole(long? roleId);
    void delResourceListByRoleIds(List<long?> roleIds);
    void delResourceListByResource(long? resourceId);
    UmsAdmin? getAdmin(string username);
    void setAdmin(UmsAdmin admin);
    List<UmsResource>? getResourceList(long? adminId);
    void setResourceList(long? adminId, List<UmsResource> resourceList);
}
