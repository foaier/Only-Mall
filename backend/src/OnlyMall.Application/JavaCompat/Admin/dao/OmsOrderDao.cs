using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface OmsOrderDao
{
    List<OmsOrder> getList(OmsOrderQueryParam queryParam);
    int delivery(List<OmsOrderDeliveryParam> deliveryParamList);
    OmsOrderDetail? getDetail(long? id);
}
