using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/sku")]
public sealed class PmsSkuStockController(PmsSkuStockService skuStockService) : ControllerBase
{
    [HttpGet("{pid:long}")]
    [OperationSummary("根据商品ID及sku编码模糊搜索sku库存")]
    public CommonResult<List<PmsSkuStock>> getList([FromRoute] long pid, [FromQuery] string? keyword)
        => CommonResult<List<PmsSkuStock>>.success(skuStockService.getList(pid, keyword));

    [HttpPost("update/{pid:long}")]
    [OperationSummary("批量更新sku库存信息")]
    public CommonResult<int?> update([FromRoute] long pid, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] List<PmsSkuStock> skuStockList)
    {
        var count = skuStockService.update(pid, skuStockList);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }
}
