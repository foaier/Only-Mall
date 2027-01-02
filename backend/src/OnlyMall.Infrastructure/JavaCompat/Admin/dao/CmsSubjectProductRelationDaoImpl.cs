using System.Data;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class CmsSubjectProductRelationDaoImpl(IDbConnection connection) : CmsSubjectProductRelationDao
{
    private IDbTransaction? transaction;
    public void setTransaction(IDbTransaction? value) => transaction = value;

    public int insertList(List<CmsSubjectProductRelation> subjectProductRelationList)
        => JavaBatchWriter.Execute(connection, transaction,
            "INSERT INTO cms_subject_product_relation (subject_id, product_id) VALUES",
            subjectProductRelationList, static item => [item.SubjectId, item.ProductId]);
}
