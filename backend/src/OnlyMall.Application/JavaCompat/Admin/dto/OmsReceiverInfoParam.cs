namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsReceiverInfoParam
{
    public long? orderId { get; set; }
    public string? receiverName { get; set; }
    public string? receiverPhone { get; set; }
    public string? receiverPostCode { get; set; }
    public string? receiverDetailAddress { get; set; }
    public string? receiverProvince { get; set; }
    public string? receiverCity { get; set; }
    public string? receiverRegion { get; set; }
    public int? status { get; set; }
}
