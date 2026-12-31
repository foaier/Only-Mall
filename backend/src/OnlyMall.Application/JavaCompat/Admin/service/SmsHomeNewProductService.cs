using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsHomeNewProductService
{
    int create(List<SmsHomeNewProduct> homeNewProductList);
    int updateSort(long? id, int? sort);
    int delete(List<long?> ids);
    int updateRecommendStatus(List<long?> ids, int? recommendStatus);
    List<SmsHomeNewProduct> list(string? productName, int? recommendStatus, int? pageSize, int? pageNum);
}
