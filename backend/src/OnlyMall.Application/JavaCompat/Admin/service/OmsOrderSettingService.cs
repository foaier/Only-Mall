using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface OmsOrderSettingService
{
    OmsOrderSetting? getItem(long? id);
    int update(long? id, OmsOrderSetting orderSetting);
}
