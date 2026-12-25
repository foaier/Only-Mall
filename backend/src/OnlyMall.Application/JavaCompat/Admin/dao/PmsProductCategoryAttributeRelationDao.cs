using OnlyMall.Domain.JavaCompat.Models.model;
using System.Data;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsProductCategoryAttributeRelationDao
{
    int insertList(List<PmsProductCategoryAttributeRelation> productCategoryAttributeRelationList);
    void setTransaction(IDbTransaction? transaction);
}
