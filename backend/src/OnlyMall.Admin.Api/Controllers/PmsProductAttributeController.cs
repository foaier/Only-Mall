using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/productAttribute")]
public sealed class PmsProductAttributeController(PmsProductAttributeService productAttributeService) : ControllerBase
{
    [HttpGet("list/{cid}")]
    [OperationSummary("根据分类查询属性列表或参数列表")]
    public CommonResult<CommonPage<PmsProductAttribute>> getList([FromRoute] long cid, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int type, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<PmsProductAttribute>>.success(CommonPage<PmsProductAttribute>.restPage(productAttributeService.getList(cid, type, pageSize, pageNum)));

    [HttpPost("create")]
    [OperationSummary("添加商品属性信息")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] PmsProductAttributeParam productAttributeParam)
        => result(productAttributeService.create(productAttributeParam));

    [HttpPost("update/{id}")]
    [OperationSummary("修改商品属性信息")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] PmsProductAttributeParam productAttributeParam)
        => result(productAttributeService.update(id, productAttributeParam));

    [HttpGet("{id}")]
    [OperationSummary("查询单个商品属性")]
    public CommonResult<PmsProductAttribute> getItem([FromRoute] long id)
        => CommonResult<PmsProductAttribute>.success(productAttributeService.getItem(id));

    [HttpPost("delete")]
    [OperationSummary("批量删除商品属性")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long?> ids)
        => result(productAttributeService.delete(ids));

    [HttpGet("attrInfo/{productCategoryId}")]
    [OperationSummary("根据商品分类的id获取商品属性及属性分类")]
    public CommonResult<List<ProductAttrInfo>> getAttrInfo([FromRoute] long productCategoryId)
        => CommonResult<List<ProductAttrInfo>>.success(productAttributeService.getProductAttrInfo(productCategoryId));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
