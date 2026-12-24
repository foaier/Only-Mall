using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/companyAddress")]
public sealed class OmsCompanyAddressController(OmsCompanyAddressService companyAddressService) : ControllerBase
{
    [HttpGet("list")]
    [OperationSummary("获取所有收货地址")]
    public CommonResult<List<OmsCompanyAddress>> list()
        => CommonResult<List<OmsCompanyAddress>>.success(companyAddressService.list());
}
