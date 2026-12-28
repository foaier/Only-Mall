using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsSkuStockDao
{
    void setTransaction(System.Data.IDbTransaction? transaction);
    int insertList(List<PmsSkuStock> skuStockList);
    int replaceList(List<PmsSkuStock> skuStockList);
}
