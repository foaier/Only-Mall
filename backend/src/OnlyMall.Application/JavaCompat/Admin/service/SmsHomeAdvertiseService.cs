using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsHomeAdvertiseService
{
    int create(SmsHomeAdvertise advertise);
    int delete(List<long?> ids);
    int updateStatus(long? id, int? status);
    SmsHomeAdvertise? getItem(long? id);
    int update(long? id, SmsHomeAdvertise advertise);
    List<SmsHomeAdvertise> list(string? name, int? type, string? endTime, int? pageSize, int? pageNum);
}
