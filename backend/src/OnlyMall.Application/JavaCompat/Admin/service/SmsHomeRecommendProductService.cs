using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsHomeRecommendProductService
{
    int create(List<SmsHomeRecommendProduct> homeRecommendProductList);
    int updateSort(long? id, int? sort);
    int delete(List<long?> ids);
    int updateRecommendStatus(List<long?> ids, int? recommendStatus);
    List<SmsHomeRecommendProduct> list(string? productName, int? recommendStatus, int? pageSize, int? pageNum);
}
