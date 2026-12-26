using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("menu")]
public sealed class UmsMenuController(UmsMenuService menuService) : ControllerBase
{
    [HttpPost("create")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsMenu umsMenu) => result(menuService.create(umsMenu));
    [HttpPost("update/{id:long}")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsMenu umsMenu) => result(menuService.update(id, umsMenu));
    [HttpGet("{id:long}")]
    public CommonResult<UmsMenu> getItem(long id) => CommonResult<UmsMenu>.success(menuService.getItem(id));
    [HttpPost("delete/{id:long}")]
    public CommonResult<int?> delete(long id) => result(menuService.delete(id));
    [HttpGet("list/{parentId:long}")]
    public CommonResult<CommonPage<UmsMenu>> list(long parentId, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<UmsMenu>>.success(CommonPage<UmsMenu>.restPage(menuService.list(parentId, pageSize, pageNum)));
    [HttpGet("treeList")]
    public CommonResult<List<UmsMenuNode>> treeList() => CommonResult<List<UmsMenuNode>>.success(menuService.treeList());
    [HttpPost("updateHidden/{id:long}")]
    public CommonResult<int?> updateHidden(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int hidden) => result(menuService.updateHidden(id, hidden));

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
