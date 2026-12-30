using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class SmsCouponParam : SmsCoupon
{
    public List<SmsCouponProductRelation>? productRelationList { get; set; }
    public List<SmsCouponProductCategoryRelation>? productCategoryRelationList { get; set; }

    public List<SmsCouponProductRelation>? getProductRelationList() => productRelationList;
    public void setProductRelationList(List<SmsCouponProductRelation>? value) => productRelationList = value;
    public List<SmsCouponProductCategoryRelation>? getProductCategoryRelationList() => productCategoryRelationList;
    public void setProductCategoryRelationList(List<SmsCouponProductCategoryRelation>? value) => productCategoryRelationList = value;
}
