using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface UmsMemberLevelService
{
    List<UmsMemberLevel> list(int? defaultStatus);
}
