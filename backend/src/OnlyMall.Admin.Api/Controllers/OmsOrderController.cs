using OnlyMall.Shared.Log;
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
    [OperationSummary("查询订单")]
    public CommonResult<CommonPage<OmsOrder>> list([ImplicitQuery, FromQuery] OmsOrderQueryParam queryParam, [FromQuery] int pageSize = 5, [FromQuery] int pageNum = 1)
        => CommonResult<CommonPage<OmsOrder>>.success(CommonPage<OmsOrder>.restPage(orderService.list(queryParam, pageSize, pageNum)));
    [HttpPost("update/delivery")]
    [OperationSummary("批量发货")]
    public CommonResult<int?> delivery([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] List<OmsOrderDeliveryParam> deliveryParamList) => result(orderService.delivery(deliveryParamList));
    [HttpPost("update/close")]
    [OperationSummary("批量关闭订单")]
    public CommonResult<int?> close([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string note) => result(orderService.close(ids, note));
    [HttpPost("delete")]
    [OperationSummary("批量删除订单")]
    public CommonResult<int?> delete([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] List<long?> ids) => result(orderService.delete(ids));
    [HttpGet("{id}")]
    [OperationSummary("获取订单详情：订单信息、商品信息、操作记录")]
    public CommonResult<OmsOrderDetail> detail(long id) => CommonResult<OmsOrderDetail>.success(orderService.detail(id));
    [HttpPost("update/receiverInfo")]
    [OperationSummary("修改收货人信息")]
    public CommonResult<int?> updateReceiverInfo([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] OmsReceiverInfoParam receiverInfoParam) => result(orderService.updateReceiverInfo(receiverInfoParam));
    [HttpPost("update/moneyInfo")]
    [OperationSummary("修改订单费用信息")]
    public CommonResult<int?> updateReceiverInfo([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromBody] OmsMoneyInfoParam moneyInfoParam) => result(orderService.updateMoneyInfo(moneyInfoParam));
    [HttpPost("update/note")]
    [OperationSummary("备注订单")]
    public CommonResult<int?> updateNote([Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] long id, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] string note, [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, FromQuery] int status)
        => result(orderService.updateNote(id, note, status));

    private static CommonResult<int?> result(int count) => count > 0 ? CommonResult<int?>.success(count) : CommonResult<int?>.failed();
}
