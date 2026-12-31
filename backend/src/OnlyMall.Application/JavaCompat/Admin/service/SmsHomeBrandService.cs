using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsHomeBrandService
{
    int create(List<SmsHomeBrand> homeBrandList);
    int updateSort(long? id, int? sort);
    int delete(List<long?> ids);
    int updateRecommendStatus(List<long?> ids, int? recommendStatus);
    List<SmsHomeBrand> list(string? brandName, int? recommendStatus, int? pageSize, int? pageNum);
}
