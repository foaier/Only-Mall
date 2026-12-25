using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface OmsOrderOperateHistoryDao
{
    int insertList(List<OmsOrderOperateHistory> orderOperateHistoryList);
}
