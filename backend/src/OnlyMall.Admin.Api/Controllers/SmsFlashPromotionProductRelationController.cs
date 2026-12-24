using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/flashProductRelation")]
public sealed class SmsFlashPromotionProductRelationController(SmsFlashPromotionProductRelationService relationService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("批量选择商品添加关联")]
    public CommonResult<int> create([FromBody] List<SmsFlashPromotionProductRelation> relationList)
        => result(relationService.create(relationList));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改关联信息")]
    public CommonResult<int> update([FromRoute] long id, [FromBody] SmsFlashPromotionProductRelation relation)
        => result(relationService.update(id, relation));

    [HttpPost("delete/{id:long}")]
    [OperationSummary("删除关联")]
    public CommonResult<int> delete([FromRoute] long id)
        => result(relationService.delete(id));

    [HttpGet("{id:long}")]
    [OperationSummary("获取关联商品促销信息")]
    public CommonResult<SmsFlashPromotionProductRelation> getItem([FromRoute] long id)
        => CommonResult<SmsFlashPromotionProductRelation>.success(relationService.getItem(id));

    [HttpGet("list")]
    [OperationSummary("分页查询不同场次关联及商品信息")]
    public CommonResult<CommonPage<SmsFlashPromotionProduct>> list([FromQuery] long flashPromotionId, [FromQuery] long flashPromotionSessionId, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsFlashPromotionProduct>>.success(CommonPage<SmsFlashPromotionProduct>.restPage(relationService.list(flashPromotionId, flashPromotionSessionId, pageSize, pageNum)));

    private static CommonResult<int> result(int count)
        => count > 0 ? CommonResult<int>.success(count) : CommonResult<int>.failed();
}
