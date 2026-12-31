using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Security.security.util;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsAdminService
{
    UmsAdmin? getAdminByUsername(string username);
    UmsAdmin? register(UmsAdminParam umsAdminParam);
    string? login(string username, string password);
    string? refreshToken(string? oldToken);
    UmsAdmin? getItem(long? id);
    List<UmsAdmin> list(string? keyword, int? pageSize, int? pageNum);
    int update(long? id, UmsAdmin admin);
    int delete(long? id);
    int updateRole(long? adminId, List<long?>? roleIds);
    List<UmsRole> getRoleList(long? adminId);
    List<UmsResource> getResourceList(long? adminId);
    int updatePassword(UpdateAdminPasswordParam updatePasswordParam);
    UserDetails loadUserByUsername(string username);
    UmsAdminCacheService getCacheService();
    void logout(string username);
}
