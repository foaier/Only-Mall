using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/returnApply")]
public sealed class OmsOrderReturnApplyController(OmsOrderReturnApplyService returnApplyService) : ControllerBase
{
    [HttpGet("list")]
    [OperationSummary("分页查询退货申请")]
    public CommonResult<CommonPage<OmsOrderReturnApply>> list([FromQuery] OmsReturnApplyQueryParam queryParam, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<OmsOrderReturnApply>>.success(CommonPage<OmsOrderReturnApply>.restPage(returnApplyService.list(queryParam, pageSize, pageNum)));

    [HttpPost("delete")]
    [OperationSummary("批量删除退货申请")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids)
        => result(returnApplyService.delete(ids.Select(id => (long?)id).ToList()));

    [HttpGet("{id:long}")]
    [OperationSummary("获取退货申请详情")]
    public CommonResult<OmsOrderReturnApplyResult> getItem([FromRoute] long id)
        => CommonResult<OmsOrderReturnApplyResult>.success(returnApplyService.getItem(id));

    [HttpPost("update/status/{id:long}")]
    [OperationSummary("修改退货申请状态")]
    public CommonResult<int?> updateStatus([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] OmsUpdateStatusParam statusParam)
        => result(returnApplyService.updateStatus(id, statusParam));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
