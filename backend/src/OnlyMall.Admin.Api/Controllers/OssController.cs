using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("aliyun/oss")]
public sealed class OssController(OssService ossService) : ControllerBase
{
    [HttpGet("policy")]
    public CommonResult<OssPolicyResult> policy() => CommonResult<OssPolicyResult>.success(ossService.policy());

    [HttpPost("callback")]
    public CommonResult<OssCallbackResult> callback() => CommonResult<OssCallbackResult>.success(ossService.callback(Request));
}
