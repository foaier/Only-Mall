using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsFlashPromotionService
{
    int create(SmsFlashPromotion flashPromotion);
    int update(long? id, SmsFlashPromotion flashPromotion);
    int delete(long? id);
    int updateStatus(long? id, int? status);
    SmsFlashPromotion? getItem(long? id);
    List<SmsFlashPromotion> list(string? keyword, int? pageSize, int? pageNum);
}
