using OnlyMall.Application.JavaCompat.Admin.dto;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface SmsFlashPromotionProductRelationDao
{
    List<SmsFlashPromotionProduct> getList(long? flashPromotionId, long? flashPromotionSessionId);
}
