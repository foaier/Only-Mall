using OnlyMall.Shared.Log;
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
    [OperationSummary("添加后台菜单")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsMenu umsMenu) => result(menuService.create(umsMenu));
    [HttpPost("update/{id}")]
    [OperationSummary("修改后台菜单")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsMenu umsMenu) => result(menuService.update(id, umsMenu));
    [HttpGet("{id}")]
    [OperationSummary("根据ID获取菜单详情")]
    public CommonResult<UmsMenu> getItem(long id) => CommonResult<UmsMenu>.success(menuService.getItem(id));
    [HttpPost("delete/{id}")]
    [OperationSummary("根据ID删除后台菜单")]
    public CommonResult<int?> delete(long id) => result(menuService.delete(id));
    [HttpGet("list/{parentId}")]
    [OperationSummary("分页查询后台菜单")]
    public CommonResult<CommonPage<UmsMenu>> list(long parentId, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<UmsMenu>>.success(CommonPage<UmsMenu>.restPage(menuService.list(parentId, pageSize, pageNum)));
    [HttpGet("treeList")]
    [OperationSummary("树形结构返回所有菜单列表")]
    public CommonResult<List<UmsMenuNode>> treeList() => CommonResult<List<UmsMenuNode>>.success(menuService.treeList());
    [HttpPost("updateHidden/{id}")]
    [OperationSummary("修改菜单显示状态")]
    public CommonResult<int?> updateHidden(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int hidden) => result(menuService.updateHidden(id, hidden));

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
