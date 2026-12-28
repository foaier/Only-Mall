namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsMoneyInfoParam
{
    public long? orderId { get; set; }
    public decimal? freightAmount { get; set; }
    public decimal? discountAmount { get; set; }
    public int? status { get; set; }
}
