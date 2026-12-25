using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface OmsOrderReturnApplyDao
{
    List<OmsOrderReturnApply> getList(OmsReturnApplyQueryParam queryParam);
    OmsOrderReturnApplyResult? getDetail(long? id);
}
