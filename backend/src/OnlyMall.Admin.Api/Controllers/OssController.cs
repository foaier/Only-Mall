using OnlyMall.Shared.Log;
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
    [OperationSummary("Oss上传签名生成")]
    public CommonResult<OssPolicyResult> policy() => CommonResult<OssPolicyResult>.success(ossService.policy());

    [HttpPost("callback")]
    [OperationSummary("Oss上传成功回调")]
    public CommonResult<OssCallbackResult> callback([FromServices] HttpRequest request)
        => CommonResult<OssCallbackResult>.success(ossService.callback(request));
}
