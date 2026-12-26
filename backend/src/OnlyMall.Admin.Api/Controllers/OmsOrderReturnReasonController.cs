using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/returnReason")]
public sealed class OmsOrderReturnReasonController(OmsOrderReturnReasonService orderReturnReasonService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加退货原因")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] OmsOrderReturnReason returnReason)
        => result(orderReturnReasonService.create(returnReason));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改退货原因")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] OmsOrderReturnReason returnReason)
        => result(orderReturnReasonService.update(id, returnReason));

    [HttpPost("delete")]
    [OperationSummary("批量删除退货原因")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids)
        => result(orderReturnReasonService.delete(ids.Select(id => (long?)id).ToList()));

    [HttpGet("list")]
    [OperationSummary("分页查询退货原因")]
    public CommonResult<CommonPage<OmsOrderReturnReason>> list([FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<OmsOrderReturnReason>>.success(CommonPage<OmsOrderReturnReason>.restPage(orderReturnReasonService.list(pageSize, pageNum)));

    [HttpGet("{id:long}")]
    [OperationSummary("获取单个退货原因详情信息")]
    public CommonResult<OmsOrderReturnReason> getItem([FromRoute] long id)
        => CommonResult<OmsOrderReturnReason>.success(orderReturnReasonService.getItem(id));

    [HttpPost("update/status")]
    [OperationSummary("修改退货原因启用状态")]
    public CommonResult<int?> updateStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids)
        => result(orderReturnReasonService.updateStatus(ids.Select(id => (long?)id).ToList(), status));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
