using Dapper;
using OnlyMall.Infrastructure.JavaCompat.Mappers.mapper;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;
using System.Data;
using System.Text;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class OmsOrderDaoImpl(IDbConnection connection) : OmsOrderDao
{
    private IDbTransaction? transaction;
    public void setTransaction(IDbTransaction? value) => transaction = value;
    public List<OmsOrder> getList(OmsOrderQueryParam queryParam)
    {
        // A null query object leaves every optional MyBatis predicate unset.
        queryParam ??= new();
        var sql = new StringBuilder("""
            SELECT *
            FROM
            oms_order
            WHERE
            delete_status=0
            """);
        var parameters = new DynamicParameters();
        if (!string.IsNullOrEmpty(queryParam.orderSn)) { sql.Append("\n\n AND order_sn=@OrderSn"); parameters.Add("OrderSn", JavaStringParameter.ForSql(queryParam.orderSn)); }
        if (queryParam.status.HasValue) { sql.Append("\n\n AND `status`=@Status"); parameters.Add("Status", queryParam.status); }
        if (queryParam.sourceType.HasValue) { sql.Append("\n\n AND source_type=@SourceType"); parameters.Add("SourceType", queryParam.sourceType); }
        if (queryParam.orderType.HasValue) { sql.Append("\n\n AND order_type=@OrderType"); parameters.Add("OrderType", queryParam.orderType); }
        if (!string.IsNullOrEmpty(queryParam.createTime)) { sql.Append("\n\n AND create_time LIKE CONCAT(@CreateTime, '%')"); parameters.Add("CreateTime", JavaStringParameter.ForSql(queryParam.createTime)); }
        if (!string.IsNullOrEmpty(queryParam.receiverKeyword)) { sql.Append("\n\n AND (\nreceiver_name LIKE CONCAT('%',@ReceiverKeyword,'%')\n OR receiver_phone LIKE CONCAT('%',@ReceiverKeyword,'%')\n)"); parameters.Add("ReceiverKeyword", JavaStringParameter.ForSql(queryParam.receiverKeyword)); }
        return MapperPagination.queryList<OmsOrder>(connection, sql.ToString(), parameters).CheckJdbcDates();
    }

    public int delivery(List<OmsOrderDeliveryParam> deliveryParamList)
    {
        JavaBatchWriter.RequireCollection(deliveryParamList);
        var parameters = new DynamicParameters();
        var ids = new List<string>();
        var serialNumbers = new StringBuilder();
        var companies = new StringBuilder();
        var times = new StringBuilder();
        var statuses = new StringBuilder();
        for (var i = 0; i < deliveryParamList.Count; i++)
        {
            var item = deliveryParamList[i];
            // A null foreach element binds SQL NULL. The service dereferences
            // it only when preparing history, after MyBatis issued the UPDATE.
            parameters.Add($"id{i}", item?.orderId);
            parameters.Add($"sn{i}", JavaStringParameter.ForSql(item?.deliverySn));
            parameters.Add($"company{i}", JavaStringParameter.ForSql(item?.deliveryCompany));
            ids.Add($"@id{i}");
            serialNumbers.Append($" WHEN @id{i} THEN @sn{i}");
            companies.Append($" WHEN @id{i} THEN @company{i}");
            times.Append($" WHEN @id{i} THEN now()");
            statuses.Append($" WHEN @id{i} THEN 2");
        }
        // A single UPDATE keeps the first matching WHEN for a repeated order ID.
        // MySQL includes the position and a fragment of the SQL in its empty-list syntax error.
        var sql = "UPDATE oms_order\n        SET\n" +
            $"        delivery_sn = CASE id\n         {serialNumbers}\n        END,\n" +
            $"        delivery_company = CASE id\n         {companies}\n        END,\n" +
            $"        delivery_time = CASE id\n         {times}\n        END,\n" +
            $"        `status` = CASE id\n         {statuses}\n        END\n" +
            $"        WHERE id IN ({string.Join(",", ids)}) AND `status` = 1";
        return connection.ExecuteJavaWrite(sql, parameters, transaction);
    }

    public OmsOrderDetail? getDetail(long? id)
    {
        const string sql = """
            SELECT o.*, oi.id, oi.product_id, oi.product_sn, oi.product_pic, oi.product_name, oi.product_brand,
                   oi.product_price, oi.product_quantity, oi.product_attr,
                   oh.id, oh.operate_man, oh.create_time, oh.order_status, oh.note
            FROM oms_order o
            LEFT JOIN oms_order_item oi ON o.id=oi.order_id
            LEFT JOIN oms_order_operate_history oh ON o.id=oh.order_id
            WHERE o.id=@id
            ORDER BY oi.id ASC, oh.create_time DESC
            """;
        OmsOrderDetail? detail = null;
        var items = new HashSet<long>();
        var histories = new HashSet<long>();
        connection.Query<OmsOrderDetail, OmsOrderItem, OmsOrderOperateHistory, OmsOrderDetail>(
            sql, (order, item, history) =>
            {
                detail ??= JdbcDates.Read(order);
                detail.orderItemList ??= [];
                detail.historyList ??= [];
                if (item?.Id is long itemId && items.Add(itemId)) detail.orderItemList.Add(item);
                if (history?.Id is long historyId && histories.Add(historyId)) detail.historyList.Add(JdbcDates.Read(history));
                return detail;
            }, new { id }, transaction, splitOn: "id,id");
        return detail;
    }
}
