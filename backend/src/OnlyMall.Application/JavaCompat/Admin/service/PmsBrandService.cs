using OnlyMall.Domain.JavaCompat.Models.model;
using OnlyMall.Application.JavaCompat.Admin.dto;

namespace OnlyMall.Application.JavaCompat.Admin.service;

/// <summary>商品品牌管理服务，对应 Java PmsBrandService。</summary>
public interface PmsBrandService
{
    List<PmsBrand> listAllBrand();
    int createBrand(PmsBrandParam pmsBrandParam);
    int updateBrand(long? id, PmsBrandParam pmsBrandParam);
    int deleteBrand(long? id);
    int deleteBrand(List<long?> ids);
    List<PmsBrand> listBrand(string? keyword, int? showStatus, int pageNum, int pageSize);
    PmsBrand? getBrand(long? id);
    int updateShowStatus(List<long?> ids, int? showStatus);
    int updateFactoryStatus(List<long?> ids, int? factoryStatus);
}
