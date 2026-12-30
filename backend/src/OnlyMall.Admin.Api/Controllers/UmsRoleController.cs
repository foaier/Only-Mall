using OnlyMall.Shared.Log;
using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("role")]
public sealed class UmsRoleController(UmsRoleService roleService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加角色")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsRole role) => result(roleService.create(role));
    [HttpPost("update/{id}")]
    [OperationSummary("修改角色")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsRole role) => result(roleService.update(id, role));
    [HttpPost("delete")]
    [OperationSummary("批量删除角色")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids) => result(roleService.delete(ids));
    [HttpGet("listAll")]
    [OperationSummary("获取所有角色")]
    public CommonResult<List<UmsRole>> listAll() => CommonResult<List<UmsRole>>.success(roleService.list());
    [HttpGet("list")]
    [OperationSummary("根据角色名称分页获取角色列表")]
    public CommonResult<CommonPage<UmsRole>> list([FromQuery] string? keyword, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<UmsRole>>.success(CommonPage<UmsRole>.restPage(roleService.list(keyword, pageSize, pageNum)));
    [HttpPost("updateStatus/{id}")]
    [OperationSummary("修改角色状态")]
    public CommonResult<int?> updateStatus(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status)
    {
        var role = new UmsRole();
        role.setStatus(status);
        return result(roleService.update(id, role));
    }
    [HttpGet("listMenu/{roleId}")]
    [OperationSummary("获取角色相关菜单")]
    public CommonResult<List<UmsMenu>> listMenu(long roleId) => CommonResult<List<UmsMenu>>.success(roleService.listMenu(roleId));
    [HttpGet("listResource/{roleId}")]
    [OperationSummary("获取角色相关资源")]
    public CommonResult<List<UmsResource>> listResource(long roleId) => CommonResult<List<UmsResource>>.success(roleService.listResource(roleId));
    [HttpPost("allocMenu")]
    [OperationSummary("给角色分配菜单")]
    public CommonResult<int?> allocMenu([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long roleId, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> menuIds)
        => CommonResult<int?>.success(roleService.allocMenu(roleId, menuIds));
    [HttpPost("allocResource")]
    [OperationSummary("给角色分配资源")]
    public CommonResult<int?> allocResource([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long roleId, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> resourceIds)
        => CommonResult<int?>.success(roleService.allocResource(roleId, resourceIds));

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
