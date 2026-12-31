using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsRoleService
{
    int create(UmsRole role);
    int update(long? id, UmsRole role);
    int delete(List<long?> ids);
    List<UmsRole> list();
    List<UmsRole> list(string? keyword, int? pageSize, int? pageNum);
    List<UmsMenu> getMenuList(long? adminId);
    List<UmsMenu> listMenu(long? roleId);
    List<UmsResource> listResource(long? roleId);
    int allocMenu(long? roleId, List<long?> menuIds);
    int allocResource(long? roleId, List<long?> resourceIds);
}
