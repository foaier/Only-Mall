using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;
using OnlyMall.Shared.Log;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("/home/brand")]
public sealed class SmsHomeBrandController(SmsHomeBrandService homeBrandService) : ControllerBase
{
    [HttpPost("create")]
    [OperationSummary("添加首页推荐品牌")]
    public CommonResult<int?> create([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] List<SmsHomeBrand> homeBrandList)
        => result(homeBrandService.create(homeBrandList));

    [HttpPost("update/sort/{id:long}")]
    [OperationSummary("修改推荐品牌排序")]
    public CommonResult<int?> updateSort([FromRoute] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int sort)
        => result(homeBrandService.updateSort(id, sort));

    [HttpPost("delete")]
    [OperationSummary("批量删除推荐品牌")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids)
        => result(homeBrandService.delete(ids.Select(id => (long?)id).ToList()));

    [HttpPost("update/recommendStatus")]
    [OperationSummary("批量修改推荐品牌状态")]
    public CommonResult<int?> updateRecommendStatus([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery(Name = "ids")] List<long> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int recommendStatus)
        => result(homeBrandService.updateRecommendStatus(ids.Select(id => (long?)id).ToList(), recommendStatus));

    [HttpGet("list")]
    [OperationSummary("分页查询推荐品牌")]
    public CommonResult<CommonPage<SmsHomeBrand>> list([FromQuery] string? brandName, [FromQuery] int? recommendStatus, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<SmsHomeBrand>>.success(CommonPage<SmsHomeBrand>.restPage(homeBrandService.list(brandName, recommendStatus, pageSize, pageNum)));

    private static CommonResult<int?> result(int count)
        => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
