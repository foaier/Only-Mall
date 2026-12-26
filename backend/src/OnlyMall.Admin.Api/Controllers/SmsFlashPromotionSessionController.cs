using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/flashSession")]
public sealed class SmsFlashPromotionSessionController(SmsFlashPromotionSessionService flashPromotionSessionService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加场次")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsFlashPromotionSession promotionSession)
        => result(flashPromotionSessionService.create(promotionSession));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改场次")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsFlashPromotionSession promotionSession)
        => result(flashPromotionSessionService.update(id, promotionSession));

    [HttpPost("update/status/{id:long}")]
    [OperationSummary("修改启用状态")]
    public CommonResult<int?> updateStatus([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status)
        => result(flashPromotionSessionService.updateStatus(id, status));

    [HttpPost("delete/{id:long}")]
    [OperationSummary("删除场次")]
    public CommonResult<int?> delete([FromRoute] long id)
        => result(flashPromotionSessionService.delete(id));

    [HttpGet("{id:long}")]
    [OperationSummary("获取场次详情")]
    public CommonResult<SmsFlashPromotionSession> getItem([FromRoute] long id)
        => CommonResult<SmsFlashPromotionSession>.success(flashPromotionSessionService.getItem(id));

    [HttpGet("list")]
    [OperationSummary("获取全部场次")]
    public CommonResult<List<SmsFlashPromotionSession>> list()
        => CommonResult<List<SmsFlashPromotionSession>>.success(flashPromotionSessionService.list());

    [HttpGet("selectList")]
    [OperationSummary("获取全部可选场次及其数量")]
    public CommonResult<List<SmsFlashPromotionSessionDetail>> selectList([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long flashPromotionId)
        => CommonResult<List<SmsFlashPromotionSessionDetail>>.success(flashPromotionSessionService.selectList(flashPromotionId));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
