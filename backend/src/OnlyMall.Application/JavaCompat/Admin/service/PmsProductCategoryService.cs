using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface PmsProductCategoryService
{
    int create(PmsProductCategoryParam pmsProductCategoryParam);
    int update(long? id, PmsProductCategoryParam pmsProductCategoryParam);
    List<PmsProductCategory> getList(long? parentId, int? pageSize, int? pageNum);
    int delete(long? id);
    PmsProductCategory? getItem(long? id);
    int updateNavStatus(List<long?> ids, int? navStatus);
    int updateShowStatus(List<long?> ids, int? showStatus);
    List<PmsProductCategoryWithChildrenItem> listWithChildren();
}
