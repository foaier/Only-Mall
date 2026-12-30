using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface CmsSubjectService
{
    List<CmsSubject> listAll();
    List<CmsSubject> list(string? keyword, int? pageNum, int? pageSize);
}
