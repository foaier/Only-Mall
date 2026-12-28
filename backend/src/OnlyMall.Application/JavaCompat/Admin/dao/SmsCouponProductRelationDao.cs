using OnlyMall.Domain.JavaCompat.Models.model;
using System.Data;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface SmsCouponProductRelationDao
{
    int insertList(List<SmsCouponProductRelation> productRelationList);
    void setTransaction(IDbTransaction? transaction);
}
