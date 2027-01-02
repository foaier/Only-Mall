using System.Data;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Shared.Serialization;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class PmsMemberPriceDaoImpl(IDbConnection connection) : PmsMemberPriceDao
{
    private IDbTransaction? transaction;
    public void setTransaction(IDbTransaction? value) => transaction = value;

    public int insertList(List<PmsMemberPrice> memberPriceList)
        => JavaBatchWriter.Execute(connection, transaction,
            "INSERT INTO pms_member_price (product_id, member_level_id, member_price, member_level_name) VALUES",
            memberPriceList, static item => [item.ProductId, item.MemberLevelId,
                JavaDecimalParameter.ForSql(item, nameof(item.MemberPrice), item.MemberPrice), item.MemberLevelName]);
}
