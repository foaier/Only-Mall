using Microsoft.AspNetCore.Mvc;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Application.JavaCompat.Admin.service;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Api;

namespace OnlyMall.Admin.Api.Controllers;

[ApiController]
[Route("order")]
public sealed class OmsOrderController(OmsOrderService orderService) : ControllerBase
{
    [HttpGet("list")]
    public CommonResult<CommonPage<OmsOrder>> list([FromQuery] OmsOrderQueryParam queryParam, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<OmsOrder>>.success(CommonPage<OmsOrder>.restPage(orderService.list(queryParam, pageSize, pageNum)));
    [HttpPost("update/delivery")]
    public CommonResult<int> delivery([FromBody] List<OmsOrderDeliveryParam> deliveryParamList) => result(orderService.delivery(deliveryParamList));
    [HttpPost("update/close")]
    public CommonResult<int> close([FromQuery] List<long> ids, [FromQuery] string note) => result(orderService.close(ids, note));
    [HttpPost("delete")]
    public CommonResult<int> delete([FromQuery] List<long> ids) => result(orderService.delete(ids));
    [HttpGet("{id:long}")]
    public CommonResult<OmsOrderDetail> detail(long id) => CommonResult<OmsOrderDetail>.success(orderService.detail(id));
    [HttpPost("update/receiverInfo")]
    public CommonResult<int> updateReceiverInfo([FromBody] OmsReceiverInfoParam receiverInfoParam) => result(orderService.updateReceiverInfo(receiverInfoParam));
    [HttpPost("update/moneyInfo")]
    public CommonResult<int> updateReceiverInfo([FromBody] OmsMoneyInfoParam moneyInfoParam) => result(orderService.updateMoneyInfo(moneyInfoParam));
    [HttpPost("update/note")]
    public CommonResult<int> updateNote([FromQuery] long id, [FromQuery] string note, [FromQuery] int status)
        => result(orderService.updateNote(id, note, status));

    private static CommonResult<int> result(int count) => count > 0 ? CommonResult<int>.success(count) : CommonResult<int>.failed();
}
