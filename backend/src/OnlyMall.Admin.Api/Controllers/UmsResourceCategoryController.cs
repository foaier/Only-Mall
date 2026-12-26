using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/resourceCategory")]
public sealed class UmsResourceCategoryController(UmsResourceCategoryService resourceCategoryService) : ControllerBase
{
    [HttpGet("listAll")]
    [OperationSummary("查询所有后台资源分类")]
    public CommonResult<List<UmsResourceCategory>> listAll()
        => CommonResult<List<UmsResourceCategory>>.success(resourceCategoryService.listAll());

    [HttpPost("create")]
    [OperationSummary("添加后台资源分类")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsResourceCategory umsResourceCategory)
        => result(resourceCategoryService.create(umsResourceCategory));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改后台资源分类")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsResourceCategory umsResourceCategory)
        => result(resourceCategoryService.update(id, umsResourceCategory));

    [HttpPost("delete/{id:long}")]
    [OperationSummary("根据ID删除后台资源分类")]
    public CommonResult<int?> delete([FromRoute] long id)
        => result(resourceCategoryService.delete(id));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
