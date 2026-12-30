using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsOrderDetail : OmsOrder
{
    public List<OmsOrderItem>? orderItemList { get; set; }
    public List<OmsOrderOperateHistory>? historyList { get; set; }

    public List<OmsOrderItem>? getOrderItemList() => orderItemList;
    public void setOrderItemList(List<OmsOrderItem>? value) => orderItemList = value;
    public List<OmsOrderOperateHistory>? getHistoryList() => historyList;
    public void setHistoryList(List<OmsOrderOperateHistory>? value) => historyList = value;
}
