using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsResourceCategoryService
{
    List<UmsResourceCategory> listAll();
    int create(UmsResourceCategory umsResourceCategory);
    int update(long? id, UmsResourceCategory umsResourceCategory);
    int delete(long? id);
}
