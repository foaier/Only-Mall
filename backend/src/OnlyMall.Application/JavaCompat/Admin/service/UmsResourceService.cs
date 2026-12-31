using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsResourceService
{
    int create(UmsResource umsResource);
    int update(long? id, UmsResource umsResource);
    UmsResource? getItem(long? id);
    int delete(long? id);
    List<UmsResource> list(long? categoryId, string? nameKeyword, string? urlKeyword, int? pageSize, int? pageNum);
    List<UmsResource> listAll();
}
