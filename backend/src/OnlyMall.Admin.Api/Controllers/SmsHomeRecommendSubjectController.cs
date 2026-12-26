using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/home/recommendSubject")]
public sealed class SmsHomeRecommendSubjectController(SmsHomeRecommendSubjectService recommendSubjectService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加首页推荐专题")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] List<SmsHomeRecommendSubject> homeRecommendSubjectList)
        => result(recommendSubjectService.create(homeRecommendSubjectList));

    [HttpPost("update/sort/{id:long}")]
    [OperationSummary("修改推荐排序")]
    public CommonResult<int?> updateSort([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int sort)
        => result(recommendSubjectService.updateSort(id, sort));

    [HttpPost("delete")]
    [OperationSummary("批量删除推荐")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids)
        => result(recommendSubjectService.delete(ids.Select(id => (long?)id).ToList()));

    [HttpPost("update/recommendStatus")]
    [OperationSummary("批量修改推荐状态")]
    public CommonResult<int?> updateRecommendStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int recommendStatus)
        => result(recommendSubjectService.updateRecommendStatus(ids.Select(id => (long?)id).ToList(), recommendStatus));

    [HttpGet("list")]
    [OperationSummary("分页查询推荐")]
    public CommonResult<CommonPage<SmsHomeRecommendSubject>> list([FromQuery] string? subjectName, [FromQuery] int? recommendStatus, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsHomeRecommendSubject>>.success(CommonPage<SmsHomeRecommendSubject>.restPage(recommendSubjectService.list(subjectName, recommendStatus, pageSize, pageNum)));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
