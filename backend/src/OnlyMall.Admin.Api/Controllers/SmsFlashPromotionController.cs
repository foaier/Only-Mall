using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/flash")]
public sealed class SmsFlashPromotionController(SmsFlashPromotionService flashPromotionService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加活动")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsFlashPromotion flashPromotion)
        => result(flashPromotionService.create(flashPromotion));

    [HttpPost("update/{id}")]
    [OperationSummary("编辑活动")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsFlashPromotion flashPromotion)
        => result(flashPromotionService.update(id, flashPromotion));

    [HttpPost("delete/{id}")]
    [OperationSummary("删除活动")]
    public CommonResult<int?> delete([FromRoute] long id)
        => result(flashPromotionService.delete(id));

    [HttpPost("update/status/{id}")]
    [OperationSummary("修改上下线状态")]
    public CommonResult<int?> update([FromRoute] long id, [ImplicitQuery, FromQuery, OnlyMall.Shared.Web.SpringDocRequired] int? status)
        => result(flashPromotionService.updateStatus(id, status));

    [HttpGet("{id}")]
    [OperationSummary("获取活动详情")]
    public CommonResult<SmsFlashPromotion> getItem([FromRoute] long id)
        => CommonResult<SmsFlashPromotion>.success(flashPromotionService.getItem(id));

    [HttpGet("list")]
    [OperationSummary("根据活动名称分页查询")]
    public CommonResult<CommonPage<SmsFlashPromotion>> getItem([FromQuery] string? keyword, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsFlashPromotion>>.success(CommonPage<SmsFlashPromotion>.restPage(flashPromotionService.list(keyword, pageSize, pageNum)));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
