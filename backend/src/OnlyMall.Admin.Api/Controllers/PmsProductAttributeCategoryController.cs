using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/productAttribute/category")]
public sealed class PmsProductAttributeCategoryController(PmsProductAttributeCategoryService productAttributeCategoryService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加商品属性分类")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string name)
    {
        var count = productAttributeCategoryService.create(name);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改商品属性分类")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string name)
    {
        var count = productAttributeCategoryService.update(id, name);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpGet("delete/{id:long}")]
    [OperationSummary("删除单个商品属性分类")]
    public CommonResult<int?> delete([FromRoute] long id)
    {
        var count = productAttributeCategoryService.delete(id);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpGet("{id:long}")]
    [OperationSummary("获取单个商品属性分类信息")]
    public CommonResult<PmsProductAttributeCategory> getItem([FromRoute] long id)
        => CommonResult<PmsProductAttributeCategory>.success(productAttributeCategoryService.getItem(id));

    [HttpGet("list")]
    [OperationSummary("分页获取所有商品属性分类")]
    public CommonResult<CommonPage<PmsProductAttributeCategory>> getList([FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<PmsProductAttributeCategory>>.success(CommonPage<PmsProductAttributeCategory>.restPage(productAttributeCategoryService.getList(pageSize, pageNum)));

    [HttpGet("list/withAttr")]
    [OperationSummary("获取所有商品属性分类及其下属性")]
    public CommonResult<List<PmsProductAttributeCategoryItem>> getListWithAttr()
        => CommonResult<List<PmsProductAttributeCategoryItem>>.success(productAttributeCategoryService.getListWithAttr());
}
