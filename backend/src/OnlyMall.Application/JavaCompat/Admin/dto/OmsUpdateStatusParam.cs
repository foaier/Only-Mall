namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsUpdateStatusParam
{
    public long? id { get; set; }
    public long? companyAddressId { get; set; }
    public decimal? returnAmount { get; set; }
    public string? handleNote { get; set; }
    public string? handleMan { get; set; }
    public string? receiveNote { get; set; }
    public string? receiveMan { get; set; }
    public int? status { get; set; }

    public long? getId() => id;
    public void setId(long? value) => id = value;
    public long? getCompanyAddressId() => companyAddressId;
    public void setCompanyAddressId(long? value) => companyAddressId = value;
    public decimal? getReturnAmount() => returnAmount;
    public void setReturnAmount(decimal? value) => returnAmount = value;
    public string? getHandleNote() => handleNote;
    public void setHandleNote(string? value) => handleNote = value;
    public string? getHandleMan() => handleMan;
    public void setHandleMan(string? value) => handleMan = value;
    public string? getReceiveNote() => receiveNote;
    public void setReceiveNote(string? value) => receiveNote = value;
    public string? getReceiveMan() => receiveMan;
    public void setReceiveMan(string? value) => receiveMan = value;
    public int? getStatus() => status;
    public void setStatus(int? value) => status = value;
}
