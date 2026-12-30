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

    public long? getOrderId() => orderId;
    public void setOrderId(long? value) => orderId = value;
    public string? getReceiverName() => receiverName;
    public void setReceiverName(string? value) => receiverName = value;
    public string? getReceiverPhone() => receiverPhone;
    public void setReceiverPhone(string? value) => receiverPhone = value;
    public string? getReceiverPostCode() => receiverPostCode;
    public void setReceiverPostCode(string? value) => receiverPostCode = value;
    public string? getReceiverDetailAddress() => receiverDetailAddress;
    public void setReceiverDetailAddress(string? value) => receiverDetailAddress = value;
    public string? getReceiverProvince() => receiverProvince;
    public void setReceiverProvince(string? value) => receiverProvince = value;
    public string? getReceiverCity() => receiverCity;
    public void setReceiverCity(string? value) => receiverCity = value;
    public string? getReceiverRegion() => receiverRegion;
    public void setReceiverRegion(string? value) => receiverRegion = value;
    public int? getStatus() => status;
    public void setStatus(int? value) => status = value;
}
