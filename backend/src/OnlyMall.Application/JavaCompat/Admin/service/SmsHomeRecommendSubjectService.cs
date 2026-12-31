using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface SmsHomeRecommendSubjectService
{
    int create(List<SmsHomeRecommendSubject> recommendSubjectList);
    int updateSort(long? id, int? sort);
    int delete(List<long?> ids);
    int updateRecommendStatus(List<long?> ids, int? recommendStatus);
    List<SmsHomeRecommendSubject> list(string? subjectName, int? recommendStatus, int? pageSize, int? pageNum);
}
