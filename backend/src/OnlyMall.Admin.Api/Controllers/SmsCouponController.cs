using OnlyMall.Shared.Log;
using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("coupon")]
public sealed class SmsCouponController(SmsCouponService couponService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加优惠券")]
    public CommonResult<object?> add([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsCouponParam couponParam)
    {
        var count = couponService.create(couponParam);
        return count > 0 ? CommonResult<object?>.success(count) : CommonResult<object?>.failed();
    }

    [HttpPost("delete/{id}")]
    [OperationSummary("删除优惠券")]
    public CommonResult<object?> delete(long id)
    {
        var count = couponService.delete(id);
        return count > 0 ? CommonResult<object?>.success(count) : CommonResult<object?>.failed();
    }

    [HttpPost("update/{id}")]
    [OperationSummary("修改优惠券")]
    public CommonResult<object?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsCouponParam couponParam)
    {
        var count = couponService.update(id, couponParam);
        return count > 0 ? CommonResult<object?>.success(count) : CommonResult<object?>.failed();
    }

    [HttpGet("list")]
    [OperationSummary("根据优惠券名称和类型分页获取优惠券列表")]
    public CommonResult<CommonPage<OnlyMall.Domain.JavaCompat.Models.model.SmsCoupon>> list([FromQuery] string? name, [FromQuery] int? type, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<OnlyMall.Domain.JavaCompat.Models.model.SmsCoupon>>.success(CommonPage<OnlyMall.Domain.JavaCompat.Models.model.SmsCoupon>.restPage(couponService.list(name, type, pageSize, pageNum)));

    [HttpGet("{id}")]
    [OperationSummary("获取单个优惠券的详细信息")]
    public CommonResult<SmsCouponParam> getItem(long id)
        => CommonResult<SmsCouponParam>.success(couponService.getItem(id));
}

