namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsOrderQueryParam
{
    public string? orderSn { get; set; }
    public string? receiverKeyword { get; set; }
    public int? status { get; set; }
    public int? orderType { get; set; }
    public int? sourceType { get; set; }
    public string? createTime { get; set; }

    public string? getOrderSn() => orderSn;
    public void setOrderSn(string? value) => orderSn = value;
    public string? getReceiverKeyword() => receiverKeyword;
    public void setReceiverKeyword(string? value) => receiverKeyword = value;
    public int? getStatus() => status;
    public void setStatus(int? value) => status = value;
    public int? getOrderType() => orderType;
    public void setOrderType(int? value) => orderType = value;
    public int? getSourceType() => sourceType;
    public void setSourceType(int? value) => sourceType = value;
    public string? getCreateTime() => createTime;
    public void setCreateTime(string? value) => createTime = value;
}
