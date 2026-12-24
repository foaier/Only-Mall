using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/couponHistory")]
public sealed class SmsCouponHistoryController(SmsCouponHistoryService historyService) : ControllerBase
{
    [HttpGet("list")]
    [OperationSummary("根据优惠券id，使用状态，订单编号分页获取领取记录")]
    public CommonResult<CommonPage<SmsCouponHistory>> list([FromQuery] long? couponId, [FromQuery] int? useStatus, [FromQuery] string? orderSn, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsCouponHistory>>.success(CommonPage<SmsCouponHistory>.restPage(historyService.list(couponId, useStatus, orderSn, pageSize, pageNum)));
}
