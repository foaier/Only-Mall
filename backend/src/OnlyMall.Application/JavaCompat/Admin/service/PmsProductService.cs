using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface PmsProductService
{
    int create(PmsProductParam productParam);
    PmsProductResult? getUpdateInfo(long? id);
    int update(long? id, PmsProductParam productParam);
    List<PmsProduct> list(PmsProductQueryParam productQueryParam, int? pageSize, int? pageNum);
    int updateVerifyStatus(List<long?> ids, int? verifyStatus, string? detail);
    int updatePublishStatus(List<long?> ids, int? publishStatus);
    int updateRecommendStatus(List<long?> ids, int? recommendStatus);
    int updateNewStatus(List<long?> ids, int? newStatus);
    int updateDeleteStatus(List<long?> ids, int? deleteStatus);
    List<PmsProduct> list(string? keyword);
}
