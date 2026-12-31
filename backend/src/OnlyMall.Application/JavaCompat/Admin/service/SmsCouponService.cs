using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsCouponService
{
    int create(dto.SmsCouponParam couponParam);
    int delete(long? id);
    int update(long? id, dto.SmsCouponParam couponParam);
    List<SmsCoupon> list(string? name, int? type, int? pageSize, int? pageNum);
    dto.SmsCouponParam? getItem(long? id);
}
