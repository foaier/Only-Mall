using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

/// <summary>商品品牌管理 Controller，对应 Java PmsBrandController。</summary>
[ApiController]
[Route("/brand")]
public sealed class PmsBrandController(PmsBrandService brandService) : ControllerBase
{
    [HttpGet("listAll")]
    [OperationSummary("获取全部品牌列表")]
    public CommonResult<List<PmsBrand>> getList() => CommonResult<List<PmsBrand>>.success(brandService.listAllBrand());

    [HttpPost("create")]
    [OperationSummary("添加品牌")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsBrandParam pmsBrand)
    {
        var count = brandService.createBrand(pmsBrand);
        return count == 1 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpPost("update/{id:long}")]
    [OperationSummary("更新品牌")]
    public CommonResult<int?> update([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] PmsBrandParam pmsBrandParam)
    {
        var count = brandService.updateBrand(id, pmsBrandParam);
        return count == 1 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpGet("delete/{id:long}")]
    [OperationSummary("删除品牌")]
    public CommonResult<object?> delete([FromRoute] long id)
    {
        var count = brandService.deleteBrand(id);
        return count == 1 ? CommonResult<object?>.success(null) : CommonResult<object?>.failed();
    }

    [HttpGet("list")]
    [OperationSummary("根据品牌名称分页获取品牌列表")]
    public CommonResult<CommonPage<PmsBrand>> getList([FromQuery] string? keyword, [FromQuery] int? showStatus,
        [FromQuery] int pageNum = 1, [FromQuery] int pageSize = 5)
        => CommonResult<CommonPage<PmsBrand>>.success(CommonPage<PmsBrand>.restPage(brandService.listBrand(keyword, showStatus, pageNum, pageSize)));

    [HttpGet("{id:long}")]
    [OperationSummary("根据编号查询品牌信息")]
    public CommonResult<PmsBrand> getItem([FromRoute] long id) => CommonResult<PmsBrand>.success(brandService.getBrand(id));

    [HttpPost("delete/batch")]
    [OperationSummary("批量删除品牌")]
    public CommonResult<int?> deleteBatch([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> ids)
    {
        var count = brandService.deleteBrand(ids);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpPost("update/showStatus")]
    [OperationSummary("批量更新显示状态")]
    public CommonResult<int?> updateShowStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int showStatus)
    {
        var count = brandService.updateShowStatus(ids, showStatus);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }

    [HttpPost("update/factoryStatus")]
    [OperationSummary("批量更新厂家制造商状态")]
    public CommonResult<int?> updateFactoryStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int factoryStatus)
    {
        var count = brandService.updateFactoryStatus(ids, factoryStatus);
        return count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
    }
}
