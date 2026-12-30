namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsReturnApplyQueryParam
{
    public long? id { get; set; }
    public string? receiverKeyword { get; set; }
    public int? status { get; set; }
    public string? createTime { get; set; }
    public string? handleMan { get; set; }
    public string? handleTime { get; set; }

    public long? getId() => id;
    public void setId(long? value) => id = value;
    public string? getReceiverKeyword() => receiverKeyword;
    public void setReceiverKeyword(string? value) => receiverKeyword = value;
    public int? getStatus() => status;
    public void setStatus(int? value) => status = value;
    public string? getCreateTime() => createTime;
    public void setCreateTime(string? value) => createTime = value;
    public string? getHandleMan() => handleMan;
    public void setHandleMan(string? value) => handleMan = value;
    public string? getHandleTime() => handleTime;
    public void setHandleTime(string? value) => handleTime = value;
}
