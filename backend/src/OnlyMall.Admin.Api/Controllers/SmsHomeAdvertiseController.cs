using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/home/advertise")]
public sealed class SmsHomeAdvertiseController(SmsHomeAdvertiseService advertiseService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加广告")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsHomeAdvertise advertise)
        => result(advertiseService.create(advertise));

    [HttpPost("delete")]
    [OperationSummary("删除广告")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids)
        => result(advertiseService.delete(ids.Select(id => (long?)id).ToList()));

    [HttpPost("update/status/{id:long}")]
    [OperationSummary("修改上下线状态")]
    public CommonResult<int?> updateStatus([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status)
        => result(advertiseService.updateStatus(id, status));

    [HttpGet("{id:long}")]
    [OperationSummary("获取广告详情")]
    public CommonResult<SmsHomeAdvertise> getItem([FromRoute] long id)
        => CommonResult<SmsHomeAdvertise>.success(advertiseService.getItem(id));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改广告")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] SmsHomeAdvertise advertise)
        => result(advertiseService.update(id, advertise));

    [HttpGet("list")]
    [OperationSummary("分页查询广告")]
    public CommonResult<CommonPage<SmsHomeAdvertise>> list([FromQuery] string? name, [FromQuery] int? type, [FromQuery] string? endTime, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsHomeAdvertise>>.success(CommonPage<SmsHomeAdvertise>.restPage(advertiseService.list(name, type, endTime, pageSize, pageNum)));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
