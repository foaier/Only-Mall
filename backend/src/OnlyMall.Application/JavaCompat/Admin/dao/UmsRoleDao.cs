using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface UmsRoleDao
{
    List<UmsMenu> getMenuList(long? adminId);
    List<UmsMenu> getMenuListByRoleId(long? roleId);
    List<UmsResource> getResourceListByRoleId(long? roleId);
}
