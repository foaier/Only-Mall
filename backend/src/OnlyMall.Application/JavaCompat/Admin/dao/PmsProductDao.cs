using OnlyMall.Application.JavaCompat.Admin.dto;

namespace OnlyMall.Application.JavaCompat.Admin.dao;

public interface PmsProductDao
{
    PmsProductResult? getUpdateInfo(long? id);
}
