using OnlyMall.Domain.JavaCompat.Models.model;
using System.Data;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface SmsCouponProductCategoryRelationDao
{
    int insertList(List<SmsCouponProductCategoryRelation> productCategoryRelationList);
    void setTransaction(IDbTransaction? transaction);
}
