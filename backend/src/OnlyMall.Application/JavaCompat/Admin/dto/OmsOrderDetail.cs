using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsOrderDetail : OmsOrder
{
    public List<OmsOrderItem>? orderItemList { get; set; }
    public List<OmsOrderOperateHistory>? historyList { get; set; }
}
