using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface PmsProductAttributeCategoryService
{
    int create(string name);
    int update(long? id, string name);
    int delete(long? id);
    PmsProductAttributeCategory? getItem(long? id);
    List<PmsProductAttributeCategory> getList(int? pageSize, int? pageNum);
    List<PmsProductAttributeCategoryItem> getListWithAttr();
}
