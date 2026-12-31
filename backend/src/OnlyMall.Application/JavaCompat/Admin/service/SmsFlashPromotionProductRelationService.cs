using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsFlashPromotionProductRelationService
{
    int create(List<SmsFlashPromotionProductRelation> relationList);
    int update(long? id, SmsFlashPromotionProductRelation relation);
    int delete(long? id);
    SmsFlashPromotionProductRelation? getItem(long? id);
    List<SmsFlashPromotionProduct> list(long? flashPromotionId, long? flashPromotionSessionId, int? pageSize, int? pageNum);
    long getCount(long? flashPromotionId, long? flashPromotionSessionId);
}
