using System.Data;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class CmsPrefrenceAreaProductRelationDaoImpl(IDbConnection connection) : CmsPrefrenceAreaProductRelationDao
{
    private IDbTransaction? transaction;
    public void setTransaction(IDbTransaction? value) => transaction = value;

    public int insertList(List<CmsPrefrenceAreaProductRelation> prefrenceAreaProductRelationList)
        => JavaBatchWriter.Execute(connection, transaction,
            "INSERT INTO cms_prefrence_area_product_relation (prefrence_area_id, product_id) VALUES",
            prefrenceAreaProductRelationList, static item => [item.PrefrenceAreaId, item.ProductId]);
}
