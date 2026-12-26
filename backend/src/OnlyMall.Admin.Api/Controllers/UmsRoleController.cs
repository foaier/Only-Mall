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
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsRole role) => result(roleService.create(role));
    [HttpPost("update/{id:long}")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsRole role) => result(roleService.update(id, role));
    [HttpPost("delete")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> ids) => result(roleService.delete(ids));
    [HttpGet("listAll")]
    public CommonResult<List<UmsRole>> listAll() => CommonResult<List<UmsRole>>.success(roleService.list());
    [HttpGet("list")]
    public CommonResult<CommonPage<UmsRole>> list([FromQuery] string? keyword, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<UmsRole>>.success(CommonPage<UmsRole>.restPage(roleService.list(keyword, pageSize, pageNum)));
    [HttpPost("updateStatus/{id:long}")]
    public CommonResult<int?> updateStatus(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status)
    {
        var role = new UmsRole();
        role.setStatus(status);
        return result(roleService.update(id, role));
    }
    [HttpGet("listMenu/{roleId:long}")]
    public CommonResult<List<UmsMenu>> listMenu(long roleId) => CommonResult<List<UmsMenu>>.success(roleService.listMenu(roleId));
    [HttpGet("listResource/{roleId:long}")]
    public CommonResult<List<UmsResource>> listResource(long roleId) => CommonResult<List<UmsResource>>.success(roleService.listResource(roleId));
    [HttpPost("allocMenu")]
    public CommonResult<int?> allocMenu([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long roleId, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> menuIds)
        => CommonResult<int?>.success(roleService.allocMenu(roleId, menuIds));
    [HttpPost("allocResource")]
    public CommonResult<int?> allocResource([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long roleId, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> resourceIds)
        => CommonResult<int?>.success(roleService.allocResource(roleId, resourceIds));

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
