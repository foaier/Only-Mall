using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface UmsAdminRoleRelationDao
{
    void setTransaction(System.Data.IDbTransaction? transaction);
    int insertList(List<UmsAdminRoleRelation> adminRoleRelationList);
    List<UmsRole> getRoleList(long? adminId);
    List<UmsResource> getResourceList(long? adminId);
    List<long?> getAdminIdList(long? resourceId);
}
