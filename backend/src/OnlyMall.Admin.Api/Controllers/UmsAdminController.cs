using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("admin")]
public sealed class UmsAdminController(UmsAdminService adminService, UmsRoleService roleService, IConfiguration configuration) : ControllerBase
{
    private string tokenHead => configuration["jwt:tokenHead"] ?? "Bearer ";
    private string tokenHeader => configuration["jwt:tokenHeader"] ?? "Authorization";

    [HttpPost("register")]
    public CommonResult<UmsAdmin> register([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsAdminParam umsAdminParam)
    {
        var admin = adminService.register(umsAdminParam);
        return admin is null ? CommonResult<UmsAdmin>.failed() : CommonResult<UmsAdmin>.success(admin);
    }

    [HttpPost("login")]
    public CommonResult<Dictionary<string, string>> login([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsAdminLoginParam umsAdminLoginParam)
    {
        var token = adminService.login(umsAdminLoginParam.username!, umsAdminLoginParam.password!);
        return token is null
            ? CommonResult<Dictionary<string, string>>.validateFailed("用户名或密码错误")
            : CommonResult<Dictionary<string, string>>.success(new() { ["token"] = token, ["tokenHead"] = tokenHead });
    }

    [HttpGet("refreshToken")]
    public CommonResult<Dictionary<string, string>> refreshToken()
    {
        var token = Request.Headers[tokenHeader].FirstOrDefault();
        var refreshed = adminService.refreshToken(token ?? string.Empty);
        return refreshed is null
            ? CommonResult<Dictionary<string, string>>.failed("token已经过期！")
            : CommonResult<Dictionary<string, string>>.success(new() { ["token"] = refreshed, ["tokenHead"] = tokenHead });
    }

    [HttpGet("info")]
    public CommonResult<Dictionary<string, object?>> getAdminInfo()
    {
        var username = User.Identity?.Name;
        if (string.IsNullOrEmpty(username)) return CommonResult<Dictionary<string, object?>>.unauthorized(null);
        var admin = adminService.getAdminByUsername(username)!;
        var data = new Dictionary<string, object?>
        {
            ["username"] = admin.getUsername(),
            ["menus"] = roleService.getMenuList(admin.getId()),
            ["icon"] = admin.getIcon()
        };
        var roles = adminService.getRoleList(admin.getId());
        if (roles.Count > 0) data["roles"] = roles.Select(role => role.getName()).ToList();
        return CommonResult<Dictionary<string, object?>>.success(data);
    }

    [HttpPost("logout")]
    public CommonResult<object> logout()
    {
        adminService.logout(User.Identity?.Name!);
        return CommonResult<object>.success(null);
    }

    [HttpGet("list")]
    public CommonResult<CommonPage<UmsAdmin>> list([FromQuery] string? keyword, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<UmsAdmin>>.success(CommonPage<UmsAdmin>.restPage(adminService.list(keyword, pageSize, pageNum)));

    [HttpGet("{id:long}")]
    public CommonResult<UmsAdmin> getItem(long id) => CommonResult<UmsAdmin>.success(adminService.getItem(id));

    [HttpPost("update/{id:long}")]
    public CommonResult<int?> update(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UmsAdmin admin)
        => result(adminService.update(id, admin));

    [HttpPost("updatePassword")]
    public CommonResult<int?> updatePassword([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] UpdateAdminPasswordParam updatePasswordParam)
    {
        var status = adminService.updatePassword(updatePasswordParam);
        return status > 0 ? CommonResult<int?>.success(status)
            : status switch
            {
                -1 => CommonResult<int?>.failed("提交参数不合法"),
                -2 => CommonResult<int?>.failed("找不到该用户"),
                -3 => CommonResult<int?>.failed("旧密码错误"),
                _ => CommonResult<int?>.failed()
            };
    }

    [HttpPost("delete/{id:long}")]
    public CommonResult<int?> delete(long id) => result(adminService.delete(id));

    [HttpPost("updateStatus/{id:long}")]
    public CommonResult<int?> updateStatus(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status)
    {
        var admin = new UmsAdmin();
        admin.setStatus(status);
        return result(adminService.update(id, admin));
    }

    [HttpPost("role/update")]
    public CommonResult<int?> updateRole([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long adminId, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> roleIds)
    {
        var count = adminService.updateRole(adminId, roleIds);
        return count >= 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpGet("role/{adminId:long}")]
    public CommonResult<List<UmsRole>> getRoleList(long adminId)
        => CommonResult<List<UmsRole>>.success(adminService.getRoleList(adminId));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
