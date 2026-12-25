using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsProductAttributeValueDao
{
    int insertList(List<PmsProductAttributeValue> productAttributeValueList);
}
