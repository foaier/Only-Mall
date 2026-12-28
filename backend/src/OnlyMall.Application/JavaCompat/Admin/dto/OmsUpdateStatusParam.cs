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
}
