namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsOrderDeliveryParam
{
    public long? orderId { get; set; }
    public string? deliveryCompany { get; set; }
    public string? deliverySn { get; set; }

    public long? getOrderId() => orderId;
    public void setOrderId(long? value) => orderId = value;
    public string? getDeliveryCompany() => deliveryCompany;
    public void setDeliveryCompany(string? value) => deliveryCompany = value;
    public string? getDeliverySn() => deliverySn;
    public void setDeliverySn(string? value) => deliverySn = value;
}
