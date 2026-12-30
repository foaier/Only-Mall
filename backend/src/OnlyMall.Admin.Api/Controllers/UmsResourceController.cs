using OnlyMall.Shared.Log;
using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Application.JavaCompat.Security.security.component;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("resource")]
public sealed class UmsResourceController(UmsResourceService resourceService, DynamicSecurityMetadataSource dynamicSecurityMetadataSource) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加后台资源")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsResource umsResource)
    {
        var count = resourceService.create(umsResource);
        dynamicSecurityMetadataSource.clearDataSource();
        return result(count);
    }

    [HttpPost("update/{id}")]
    [OperationSummary("修改后台资源")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsResource umsResource)
    {
        var count = resourceService.update(id, umsResource);
        dynamicSecurityMetadataSource.clearDataSource();
        return result(count);
    }

    [HttpGet("{id}")]
    [OperationSummary("根据ID获取资源详情")]
    public CommonResult<UmsResource> getItem(long id) => CommonResult<UmsResource>.success(resourceService.getItem(id));

    [HttpPost("delete/{id}")]
    [OperationSummary("根据ID删除后台资源")]
    public CommonResult<int?> delete(long id)
    {
        var count = resourceService.delete(id);
        dynamicSecurityMetadataSource.clearDataSource();
        return result(count);
    }

    [HttpGet("list")]
    [OperationSummary("分页模糊查询后台资源")]
    public CommonResult<CommonPage<UmsResource>> list([FromQuery] long? categoryId, [FromQuery] string? nameKeyword,
        [FromQuery] string? urlKeyword, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<UmsResource>>.success(CommonPage<UmsResource>.restPage(resourceService.list(categoryId, nameKeyword, urlKeyword, pageSize, pageNum)));

    [HttpGet("listAll")]
    [OperationSummary("查询所有后台资源")]
    public CommonResult<List<UmsResource>> listAll() => CommonResult<List<UmsResource>>.success(resourceService.listAll());

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
