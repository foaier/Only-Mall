namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsOrderQueryParam
{
    public string? orderSn { get; set; }
    public string? receiverKeyword { get; set; }
    public int? status { get; set; }
    public int? orderType { get; set; }
    public int? sourceType { get; set; }
    public string? createTime { get; set; }
}
