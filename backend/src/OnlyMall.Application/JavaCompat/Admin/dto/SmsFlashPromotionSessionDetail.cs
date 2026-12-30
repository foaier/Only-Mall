using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class SmsFlashPromotionSessionDetail : SmsFlashPromotionSession
{
    public long? productCount { get; set; }

    public long? getProductCount() => productCount;
    public void setProductCount(long? value) => productCount = value;
}
