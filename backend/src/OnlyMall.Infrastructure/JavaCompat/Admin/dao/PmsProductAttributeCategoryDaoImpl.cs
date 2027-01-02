using Dapper;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;
using System.Data;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class PmsProductAttributeCategoryDaoImpl(IDbConnection connection) : PmsProductAttributeCategoryDao
{
    public List<PmsProductAttributeCategoryItem> getListWithAttr()
    {
        const string sql = "SELECT pac.id AS Id, pac.name AS Name, pa.id AS AttributeId, pa.name AS AttributeName " +
            "FROM pms_product_attribute_category pac LEFT JOIN pms_product_attribute pa " +
            "ON pac.id = pa.product_attribute_category_id AND pa.type = 1";
        var rows = connection.Query<AttributeCategoryRow>(sql).AsList();
        return rows.GroupBy(row => row.Id).Select(group =>
        {
            var first = group.First();
            var category = new PmsProductAttributeCategoryItem();
            category.setId(first.Id);
            category.setName(first.Name);
            category.setProductAttributeList(group.Where(row => row.AttributeId.HasValue).Select(row =>
            {
                var attribute = new PmsProductAttribute();
                attribute.setId(row.AttributeId);
                attribute.setName(row.AttributeName);
                return attribute;
            }).ToList());
            return category;
        }).ToList();
    }

    private sealed class AttributeCategoryRow
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public long? AttributeId { get; set; }
        public string? AttributeName { get; set; }
    }
}
