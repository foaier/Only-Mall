using Dapper;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Application.JavaCompat.Admin.dto;
using System.Data;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class PmsProductAttributeDaoImpl(IDbConnection connection) : PmsProductAttributeDao
{
    public List<ProductAttrInfo> getProductAttrInfo(long? productCategoryId)
    {
        const string sql = "SELECT pa.id AS AttributeId, pac.id AS AttributeCategoryId " +
            "FROM pms_product_category_attribute_relation pcar " +
            "LEFT JOIN pms_product_attribute pa ON pa.id = pcar.product_attribute_id " +
            "LEFT JOIN pms_product_attribute_category pac ON pa.product_attribute_category_id = pac.id " +
            "WHERE pcar.product_category_id = @ProductCategoryId";
        // MyBatis retains a null list entry for an unmatched relation when both projected values are null.
        return connection.Query<ProductAttrInfo>(sql, new { ProductCategoryId = productCategoryId })
            .Select(row => row.attributeId is null && row.attributeCategoryId is null ? null! : row).ToList();
    }
}
