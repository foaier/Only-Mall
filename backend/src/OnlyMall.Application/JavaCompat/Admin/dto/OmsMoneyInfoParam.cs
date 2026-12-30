namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsMoneyInfoParam
{
    public long? orderId { get; set; }
    public decimal? freightAmount { get; set; }
    public decimal? discountAmount { get; set; }
    public int? status { get; set; }

    public long? getOrderId() => orderId;
    public void setOrderId(long? value) => orderId = value;
    public decimal? getFreightAmount() => freightAmount;
    public void setFreightAmount(decimal? value) => freightAmount = value;
    public decimal? getDiscountAmount() => discountAmount;
    public void setDiscountAmount(decimal? value) => discountAmount = value;
    public int? getStatus() => status;
    public void setStatus(int? value) => status = value;
}
