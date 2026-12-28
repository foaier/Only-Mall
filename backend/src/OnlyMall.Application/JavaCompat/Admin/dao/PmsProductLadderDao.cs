using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsProductLadderDao
{
    void setTransaction(System.Data.IDbTransaction? transaction);
    int insertList(List<PmsProductLadder> productLadderList);
}
