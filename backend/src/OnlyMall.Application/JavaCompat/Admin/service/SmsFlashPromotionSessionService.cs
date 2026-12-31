using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsFlashPromotionSessionService
{
    int create(SmsFlashPromotionSession promotionSession);
    int update(long? id, SmsFlashPromotionSession promotionSession);
    int updateStatus(long? id, int? status);
    int delete(long? id);
    SmsFlashPromotionSession? getItem(long? id);
    List<SmsFlashPromotionSession> list();
    List<SmsFlashPromotionSessionDetail> selectList(long? flashPromotionId);
}
