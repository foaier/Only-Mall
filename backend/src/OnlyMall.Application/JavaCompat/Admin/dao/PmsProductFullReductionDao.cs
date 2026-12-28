using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsProductFullReductionDao
{
    void setTransaction(System.Data.IDbTransaction? transaction);
    int insertList(List<PmsProductFullReduction> productFullReductionList);
}
