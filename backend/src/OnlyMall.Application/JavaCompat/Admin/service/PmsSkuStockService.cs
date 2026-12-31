using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface PmsSkuStockService
{
    List<PmsSkuStock> getList(long? pid, string? keyword);
    int update(long? pid, List<PmsSkuStock> skuStockList);
}
