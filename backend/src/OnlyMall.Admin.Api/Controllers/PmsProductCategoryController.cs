using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/productCategory")]
public sealed class PmsProductCategoryController(PmsProductCategoryService productCategoryService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加商品分类")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsProductCategoryParam productCategoryParam)
        => result(productCategoryService.create(productCategoryParam));

    [HttpPost("update/{id:long}")]
    [OperationSummary("修改商品分类")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsProductCategoryParam productCategoryParam)
        => result(productCategoryService.update(id, productCategoryParam));

    [HttpGet("list/{parentId:long}")]
    [OperationSummary("分页查询商品分类")]
    public CommonResult<CommonPage<PmsProductCategory>> getList([FromRoute] long parentId, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<PmsProductCategory>>.success(CommonPage<PmsProductCategory>.restPage(productCategoryService.getList(parentId, pageSize, pageNum)));

    [HttpGet("{id:long}")]
    [OperationSummary("根据id获取商品分类")]
    public CommonResult<PmsProductCategory> getItem([FromRoute] long id)
        => CommonResult<PmsProductCategory>.success(productCategoryService.getItem(id));

    [HttpPost("delete/{id:long}")]
    [OperationSummary("删除商品分类")]
    public CommonResult<int?> delete([FromRoute] long id)
        => result(productCategoryService.delete(id));

    [HttpPost("update/navStatus")]
    [OperationSummary("修改导航栏显示状态")]
    public CommonResult<int?> updateNavStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int navStatus)
        => result(productCategoryService.updateNavStatus(ids.Select(id => (long?)id).ToList(), navStatus));

    [HttpPost("update/showStatus")]
    [OperationSummary("修改显示状态")]
    public CommonResult<int?> updateShowStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int showStatus)
        => result(productCategoryService.updateShowStatus(ids.Select(id => (long?)id).ToList(), showStatus));

    [HttpGet("list/withChildren")]
    [OperationSummary("查询所有一级分类及子分类")]
    public CommonResult<List<PmsProductCategoryWithChildrenItem>> listWithChildren()
        => CommonResult<List<PmsProductCategoryWithChildrenItem>>.success(productCategoryService.listWithChildren());

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
