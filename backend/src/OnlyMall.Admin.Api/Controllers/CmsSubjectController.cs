using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/subject")]
public sealed class CmsSubjectController(CmsSubjectService subjectService) : ControllerBase
{
    [HttpGet("listAll")]
    [OperationSummary("获取全部商品专题")]
    public CommonResult<List<CmsSubject>> listAll()
        => CommonResult<List<CmsSubject>>.success(subjectService.listAll());

    [HttpGet("list")]
    [OperationSummary("根据专题名称分页获取商品专题")]
    public CommonResult<CommonPage<CmsSubject>> getList([FromQuery] string? keyword, [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
        => CommonResult<CommonPage<CmsSubject>>.success(CommonPage<CmsSubject>.restPage(subjectService.list(keyword, pageNum, pageSize)));
}
