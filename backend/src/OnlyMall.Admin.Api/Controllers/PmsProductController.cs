using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("product")]
public sealed class PmsProductController(PmsProductService productService) : ControllerBase
{
    [HttpPost("create")]
    public CommonResult<int> create([FromBody] PmsProductParam productParam) => result(productService.create(productParam));
    [HttpGet("updateInfo/{id:long}")]
    public CommonResult<PmsProductResult> getUpdateInfo(long id) => CommonResult<PmsProductResult>.success(productService.getUpdateInfo(id));
    [HttpPost("update/{id:long}")]
    public CommonResult<int> update(long id, [FromBody] PmsProductParam productParam) => result(productService.update(id, productParam));
    [HttpGet("list")]
    public CommonResult<CommonPage<PmsProduct>> getList([FromQuery] PmsProductQueryParam productQueryParam,
        [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<PmsProduct>>.success(CommonPage<PmsProduct>.restPage(productService.list(productQueryParam, pageSize, pageNum)));
    [HttpGet("simpleList")]
    public CommonResult<List<PmsProduct>> getList([FromQuery] string? keyword)
        => CommonResult<List<PmsProduct>>.success(productService.list(keyword));
    [HttpPost("update/verifyStatus")]
    public CommonResult<int> updateVerifyStatus([FromQuery] List<long> ids, [FromQuery] int verifyStatus, [FromQuery] string detail)
        => result(productService.updateVerifyStatus(ids, verifyStatus, detail));
    [HttpPost("update/publishStatus")]
    public CommonResult<int> updatePublishStatus([FromQuery] List<long> ids, [FromQuery] int publishStatus)
        => result(productService.updatePublishStatus(ids, publishStatus));
    [HttpPost("update/recommendStatus")]
    public CommonResult<int> updateRecommendStatus([FromQuery] List<long> ids, [FromQuery] int recommendStatus)
        => result(productService.updateRecommendStatus(ids, recommendStatus));
    [HttpPost("update/newStatus")]
    public CommonResult<int> updateNewStatus([FromQuery] List<long> ids, [FromQuery] int newStatus)
        => result(productService.updateNewStatus(ids, newStatus));
    [HttpPost("update/deleteStatus")]
    public CommonResult<int> updateDeleteStatus([FromQuery] List<long> ids, [FromQuery] int deleteStatus)
        => result(productService.updateDeleteStatus(ids, deleteStatus));

    private static CommonResult<int> result(int count) => count > 0 ? CommonResult<int>.success(count) : CommonResult<int>.failed();
}
