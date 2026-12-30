using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface OmsOrderReturnApplyService
{
    List<OmsOrderReturnApply> list(OmsReturnApplyQueryParam queryParam, int? pageSize, int? pageNum);
    int delete(List<long?> ids);
    int updateStatus(long? id, OmsUpdateStatusParam statusParam);
    OmsOrderReturnApplyResult? getItem(long? id);
}
