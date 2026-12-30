using OnlyMall.Shared.Log;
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
    [OperationSummary("创建商品")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsProductParam productParam) => result(productService.create(productParam));
    [HttpGet("updateInfo/{id}")]
    [OperationSummary("根据商品id获取商品编辑信息")]
    public CommonResult<PmsProductResult> getUpdateInfo(long id) => CommonResult<PmsProductResult>.success(productService.getUpdateInfo(id));
    [HttpPost("update/{id}")]
    [OperationSummary("更新商品")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsProductParam productParam) => result(productService.update(id, productParam));
    [HttpGet("list")]
    [OperationSummary("查询商品")]
    public CommonResult<CommonPage<PmsProduct>> getList([ImplicitQuery, FromQuery] PmsProductQueryParam productQueryParam,
        [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<PmsProduct>>.success(CommonPage<PmsProduct>.restPage(productService.list(productQueryParam, pageSize, pageNum)));
    [HttpGet("simpleList")]
    [OperationSummary("根据商品名称或货号模糊查询")]
    public CommonResult<List<PmsProduct>> getList([ImplicitQuery, FromQuery] string? keyword = null)
        => CommonResult<List<PmsProduct>>.success(productService.list(keyword));
    [HttpPost("update/verifyStatus")]
    [OperationSummary("批量修改审核状态")]
    public CommonResult<int?> updateVerifyStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int verifyStatus, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string detail)
        => result(productService.updateVerifyStatus(ids, verifyStatus, detail));
    [HttpPost("update/publishStatus")]
    [OperationSummary("批量上下架商品")]
    public CommonResult<int?> updatePublishStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int publishStatus)
        => result(productService.updatePublishStatus(ids, publishStatus));
    [HttpPost("update/recommendStatus")]
    [OperationSummary("批量推荐商品")]
    public CommonResult<int?> updateRecommendStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int recommendStatus)
        => result(productService.updateRecommendStatus(ids, recommendStatus));
    [HttpPost("update/newStatus")]
    [OperationSummary("批量设为新品")]
    public CommonResult<int?> updateNewStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int newStatus)
        => result(productService.updateNewStatus(ids, newStatus));
    [HttpPost("update/deleteStatus")]
    [OperationSummary("批量修改删除状态")]
    public CommonResult<int?> updateDeleteStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int deleteStatus)
        => result(productService.updateDeleteStatus(ids, deleteStatus));

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
