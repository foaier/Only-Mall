using OnlyMall.Shared.Log;
using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Demo.demo.dto;
using OnlyMall.Application.JavaCompat.Demo.demo.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Demo.Api.Controllers;

[ApiController]
public sealed class DemoController(DemoService demoService, ILogger<DemoController> logger) : ControllerBase
{
    [HttpGet("/brand/listAll")]
    [OperationSummary("获取全部品牌列表")]
    public CommonResult<List<PmsBrand>> getBrandList()
        => CommonResult<List<PmsBrand>>.success(demoService.listAllBrand());

    [HttpPost("/brand/create")]
    [OperationSummary("添加品牌")]
    public CommonResult<object?> createBrand([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsBrandDto pmsBrand)
    {
        var count = demoService.createBrand(pmsBrand);
        if (count == 1)
        {
            logger.LogDebug("createBrand success:{Brand}", pmsBrand);
            return CommonResult<object?>.success(pmsBrand);
        }
        logger.LogDebug("createBrand failed:{Brand}", pmsBrand);
        return CommonResult<object?>.failed("操作失败");
    }

    [HttpPost("/brand/update/{id}")]
    [OperationSummary("更新品牌")]
    public CommonResult<object?> updateBrand(long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsBrandDto pmsBrandDto)
    {
        var count = demoService.updateBrand(id, pmsBrandDto);
        if (count == 1)
        {
            logger.LogDebug("updateBrand success:{Brand}", pmsBrandDto);
            return CommonResult<object?>.success(pmsBrandDto);
        }
        logger.LogDebug("updateBrand failed:{Brand}", pmsBrandDto);
        return CommonResult<object?>.failed("操作失败");
    }

    [HttpGet("/brand/delete/{id}")]
    [OperationSummary("删除品牌")]
    public CommonResult<object?> deleteBrand(long id)
    {
        var count = demoService.deleteBrand(id);
        if (count == 1)
        {
            logger.LogDebug("deleteBrand success :id={Id}", id);
            return CommonResult<object?>.success(null);
        }
        logger.LogDebug("deleteBrand failed :id={Id}", id);
        return CommonResult<object?>.failed("操作失败");
    }

    [HttpGet("/brand/list")]
    [OperationSummary("分页获取品牌列表")]
    public CommonResult<CommonPage<PmsBrand>> listBrand([FromQuery] int pageNum = 1, [FromQuery] int pageSize = 3)
        => CommonResult<CommonPage<PmsBrand>>.success(CommonPage<PmsBrand>.restPage(demoService.listBrand(pageNum, pageSize)));

    [HttpGet("/brand/{id}")]
    [OperationSummary("根据编号查询品牌信息")]
    public CommonResult<PmsBrand> brand(long id)
        => CommonResult<PmsBrand>.success(demoService.getBrand(id));
}
