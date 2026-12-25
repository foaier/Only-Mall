using OnlyMall.Application.JavaCompat.Admin.dto;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsProductAttributeDao
{
    List<ProductAttrInfo> getProductAttrInfo(long? productCategoryId);
}
