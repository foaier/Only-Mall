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
    public CommonResult<object?> add([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsCouponParam couponParam)
    {
        var count = couponService.create(couponParam);
        return count > 0 ? CommonResult<object?>.success(count) : CommonResult<object?>.failed();
    }

    [HttpPost("delete/{id:long}")]
    public CommonResult<object?> delete(long id)
    {
        var count = couponService.delete(id);
        return count > 0 ? CommonResult<object?>.success(count) : CommonResult<object?>.failed();
    }

    [HttpPost("update/{id:long}")]
    public CommonResult<object?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsCouponParam couponParam)
    {
        var count = couponService.update(id, couponParam);
        return count > 0 ? CommonResult<object?>.success(count) : CommonResult<object?>.failed();
    }

    [HttpGet("list")]
    public CommonResult<CommonPage<OnlyMall.Domain.JavaCompat.Models.model.SmsCoupon>> list([FromQuery] string? name, [FromQuery] int? type, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<OnlyMall.Domain.JavaCompat.Models.model.SmsCoupon>>.success(CommonPage<OnlyMall.Domain.JavaCompat.Models.model.SmsCoupon>.restPage(couponService.list(name, type, pageSize, pageNum)));

    [HttpGet("{id:long}")]
    public CommonResult<SmsCouponParam> getItem(long id)
        => CommonResult<SmsCouponParam>.success(couponService.getItem(id));
}

