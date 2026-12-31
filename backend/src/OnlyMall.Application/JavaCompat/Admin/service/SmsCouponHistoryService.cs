using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsCouponHistoryService
{
    List<SmsCouponHistory> list(long? couponId, int? useStatus, string? orderSn, int? pageSize, int? pageNum);
}
