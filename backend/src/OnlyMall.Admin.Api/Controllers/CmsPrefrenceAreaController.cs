using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/prefrenceArea")]
public sealed class CmsPrefrenceAreaController(CmsPrefrenceAreaService prefrenceAreaService) : ControllerBase
{
    [HttpGet("listAll")]
    [OperationSummary("获取所有商品优选")]
    public CommonResult<List<CmsPrefrenceArea>> listAll()
        => CommonResult<List<CmsPrefrenceArea>>.success(prefrenceAreaService.listAll());
}
