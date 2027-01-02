using Dapper;
using OnlyMall.Infrastructure.JavaCompat.Mappers.mapper;
using OnlyMall.Application.JavaCompat.Admin.dao;
using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;
using System.Data;
using System.Text;

namespace OnlyMall.Infrastructure.JavaCompat.Admin.dao;

public sealed class OmsOrderReturnApplyDaoImpl(IDbConnection connection) : OmsOrderReturnApplyDao
{
    public List<OmsOrderReturnApply> getList(OmsReturnApplyQueryParam queryParam)
    {
        // A null query object leaves every optional MyBatis predicate unset.
        queryParam ??= new();
        var sql = new StringBuilder("""
            SELECT
            id AS Id,
            create_time AS CreateTime,
            member_username AS MemberUsername,
            product_real_price AS ProductRealPrice,
            product_count AS ProductCount,
            return_name AS ReturnName,
            status AS Status,
            handle_time AS HandleTime
            FROM
            oms_order_return_apply
            WHERE
            1 = 1
            """);
        var parameters = new DynamicParameters();
        if (queryParam.id.HasValue)
        {
            sql.Append("\n\n AND id = @Id");
            parameters.Add("Id", queryParam.id);
        }
        if (queryParam.status.HasValue)
        {
            sql.Append("\n\n AND status = @Status");
            parameters.Add("Status", queryParam.status);
        }
        if (!string.IsNullOrEmpty(queryParam.handleMan))
        {
            sql.Append("\n\n AND handle_man = @HandleMan");
            parameters.Add("HandleMan", JavaStringParameter.ForSql(queryParam.handleMan));
        }
        if (!string.IsNullOrEmpty(queryParam.createTime))
        {
            sql.Append("\n\n AND create_time LIKE CONCAT(@CreateTime, '%')");
            parameters.Add("CreateTime", JavaStringParameter.ForSql(queryParam.createTime));
        }
        if (!string.IsNullOrEmpty(queryParam.handleTime))
        {
            sql.Append("\n\n AND handle_time LIKE CONCAT(@HandleTime, '%')");
            parameters.Add("HandleTime", JavaStringParameter.ForSql(queryParam.handleTime));
        }
        if (!string.IsNullOrEmpty(queryParam.receiverKeyword))
        {
            sql.Append("\n\n AND (return_name LIKE CONCAT('%', @ReceiverKeyword, '%')\n OR return_phone LIKE CONCAT('%', @ReceiverKeyword, '%'))");
            parameters.Add("ReceiverKeyword", JavaStringParameter.ForSql(queryParam.receiverKeyword));
        }
        return MapperPagination.queryList<OmsOrderReturnApply>(connection, sql.ToString(), parameters).CheckJdbcDates();
    }

    public OmsOrderReturnApplyResult? getDetail(long? id)
    {
        // The Java projection deliberately excludes the two company-address status flags.
        const string sql = """
            SELECT ra.*, ca.id, ca.address_name, ca.name, ca.phone, ca.province, ca.city, ca.region, ca.detail_address
            FROM oms_order_return_apply ra
            LEFT JOIN oms_company_address ca ON ra.company_address_id=ca.id
            WHERE ra.id=@id
            """;
        return connection.Query<OmsOrderReturnApplyResult, OmsCompanyAddress, OmsOrderReturnApplyResult>(
            sql, (row, address) =>
            {
                JdbcDates.Read(row);
                row.companyAddress = address;
                return row;
            }, new { id }, splitOn: "id").SingleOrDefault();
    }
}
