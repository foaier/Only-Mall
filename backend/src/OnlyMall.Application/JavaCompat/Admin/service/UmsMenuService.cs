using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsMenuService
{
    int create(UmsMenu umsMenu);
    int update(long? id, UmsMenu umsMenu);
    UmsMenu? getItem(long? id);
    int delete(long? id);
    List<UmsMenu> list(long? parentId, int? pageSize, int? pageNum);
    List<UmsMenuNode> treeList();
    int updateHidden(long? id, int? hidden);
}
