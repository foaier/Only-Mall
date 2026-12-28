using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface CmsSubjectProductRelationDao
{
    void setTransaction(System.Data.IDbTransaction? transaction);
    int insertList(List<CmsSubjectProductRelation> subjectProductRelationList);
}
