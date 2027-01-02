using System.Data;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Serialization;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class OmsOrderOperateHistoryDaoImpl(IDbConnection connection) : OmsOrderOperateHistoryDao
{
    private IDbTransaction? transaction;
    public void setTransaction(IDbTransaction? value) => transaction = value;

    public int insertList(List<OmsOrderOperateHistory> orderOperateHistoryList)
        => JavaBatchWriter.Execute(connection, transaction,
            "INSERT INTO oms_order_operate_history (order_id, operate_man, create_time, order_status, note) VALUES",
            orderOperateHistoryList, static item => [item.OrderId, item.OperateMan,
                JavaDateParameter.ForSql(item, nameof(item.CreateTime), item.CreateTime), item.OrderStatus, item.Note]);
}
