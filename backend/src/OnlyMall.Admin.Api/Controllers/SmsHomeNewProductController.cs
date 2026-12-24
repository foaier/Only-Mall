using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/home/newProduct")]
public sealed class SmsHomeNewProductController(SmsHomeNewProductService homeNewProductService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加首页新品")]
    public CommonResult<int> create([FromBody] List<SmsHomeNewProduct> homeNewProductList)
        => result(homeNewProductService.create(homeNewProductList));

    [HttpPost("update/sort/{id:long}")]
    [OperationSummary("修改首页新品排序")]
    public CommonResult<int> updateSort([FromRoute] long id, [FromQuery] int sort)
        => result(homeNewProductService.updateSort(id, sort));

    [HttpPost("delete")]
    [OperationSummary("批量删除首页新品")]
    public CommonResult<int> delete([FromQuery(Name = "ids")] List<long> ids)
        => result(homeNewProductService.delete(ids.Select(id => (long?)id).ToList()));

    [HttpPost("update/recommendStatus")]
    [OperationSummary("批量修改首页新品状态")]
    public CommonResult<int> updateRecommendStatus([FromQuery(Name = "ids")] List<long> ids, [FromQuery] int recommendStatus)
        => result(homeNewProductService.updateRecommendStatus(ids.Select(id => (long?)id).ToList(), recommendStatus));

    [HttpGet("list")]
    [OperationSummary("分页查询首页新品")]
    public CommonResult<CommonPage<SmsHomeNewProduct>> list([FromQuery] string? productName, [FromQuery] int? recommendStatus, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsHomeNewProduct>>.success(CommonPage<SmsHomeNewProduct>.restPage(homeNewProductService.list(productName, recommendStatus, pageSize, pageNum)));

    private static CommonResult<int> result(int count)
        => count > 0 ? CommonResult<int>.success(count) : CommonResult<int>.failed();
}
