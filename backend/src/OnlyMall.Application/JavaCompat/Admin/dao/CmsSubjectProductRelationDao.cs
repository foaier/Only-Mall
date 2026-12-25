using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface CmsSubjectProductRelationDao
{
    int insertList(List<CmsSubjectProductRelation> subjectProductRelationList);
}
