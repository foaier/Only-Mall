using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/memberLevel")]
public sealed class UmsMemberLevelController(UmsMemberLevelService memberLevelService) : ControllerBase
{
    [HttpGet("list")]
    [OperationSummary("查询所有会员等级")]
    public CommonResult<List<UmsMemberLevel>> list([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int defaultStatus)
        => CommonResult<List<UmsMemberLevel>>.success(memberLevelService.list(defaultStatus));
}
