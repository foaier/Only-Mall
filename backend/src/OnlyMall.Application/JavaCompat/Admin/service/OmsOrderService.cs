using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface OmsOrderService
{
    List<OmsOrder> list(OmsOrderQueryParam queryParam, int? pageSize, int? pageNum);
    int delivery(List<OmsOrderDeliveryParam> deliveryParamList);
    int close(List<long?> ids, string? note);
    int delete(List<long?> ids);
    OmsOrderDetail? detail(long? id);
    int updateReceiverInfo(OmsReceiverInfoParam receiverInfoParam);
    int updateMoneyInfo(OmsMoneyInfoParam moneyInfoParam);
    int updateNote(long? id, string? note, int? status);
}
