using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class PmsProductCategoryWithChildrenItem : PmsProductCategory
{
    public List<PmsProductCategory> children { get; set; } = null!;
}
