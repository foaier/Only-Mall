using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class PmsProductAttributeCategoryItem : PmsProductAttributeCategory
{
    public List<PmsProductAttribute> ProductAttributeList { get; set; } = null!;
    public List<PmsProductAttribute> getProductAttributeList() => ProductAttributeList;
    public void setProductAttributeList(List<PmsProductAttribute> value) => ProductAttributeList = value;
}
