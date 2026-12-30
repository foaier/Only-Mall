using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface OmsOrderReturnReasonService
{
    int create(OmsOrderReturnReason returnReason);
    int update(long? id, OmsOrderReturnReason returnReason);
    int delete(List<long?> ids);
    List<OmsOrderReturnReason> list(int? pageSize, int? pageNum);
    int updateStatus(List<long?> ids, int? status);
    OmsOrderReturnReason? getItem(long? id);
}
