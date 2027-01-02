using System.Data;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class PmsProductAttributeValueDaoImpl(IDbConnection connection) : PmsProductAttributeValueDao
{
    private IDbTransaction? transaction;
    public void setTransaction(IDbTransaction? value) => transaction = value;

    public int insertList(List<PmsProductAttributeValue> productAttributeValueList)
        => JavaBatchWriter.Execute(connection, transaction,
            "INSERT INTO pms_product_attribute_value (product_id, product_attribute_id, value) VALUES",
            productAttributeValueList, static item => [item.ProductId, item.ProductAttributeId, item.Value]);
}
