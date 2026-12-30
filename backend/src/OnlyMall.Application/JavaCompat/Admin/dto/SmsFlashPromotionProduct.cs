using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class SmsFlashPromotionProduct : SmsFlashPromotionProductRelation
{
    public PmsProduct? product { get; set; }

    public PmsProduct? getProduct() => product;
    public void setProduct(PmsProduct? value) => product = value;
}
