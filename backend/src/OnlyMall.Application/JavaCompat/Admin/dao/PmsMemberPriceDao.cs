using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsMemberPriceDao
{
    int insertList(List<PmsMemberPrice> memberPriceList);
}
