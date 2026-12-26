using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/orderSetting")]
public sealed class OmsOrderSettingController(OmsOrderSettingService orderSettingService) : ControllerBase
{
    [HttpGet("{id:long}")]
    [OperationSummary("获取指定订单设置")]
    public CommonResult<OmsOrderSetting> getItem([FromRoute] long id) => CommonResult<OmsOrderSetting>.success(orderSettingService.getItem(id));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改指定订单设置")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] OmsOrderSetting orderSetting)
    {
        var count = orderSettingService.update(id, orderSetting);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }
}
