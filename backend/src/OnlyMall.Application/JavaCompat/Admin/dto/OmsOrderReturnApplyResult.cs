using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class OmsOrderReturnApplyResult : OmsOrderReturnApply
{
    public OmsCompanyAddress? companyAddress { get; set; }

    public OmsCompanyAddress? getCompanyAddress() => companyAddress;
    public void setCompanyAddress(OmsCompanyAddress? value) => companyAddress = value;
}
