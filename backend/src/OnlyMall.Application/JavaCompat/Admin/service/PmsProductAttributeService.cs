using OnlyMall.Application.JavaCompat.Admin.dto;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.service;

public interface PmsProductAttributeService
{
    List<PmsProductAttribute> getList(long? cid, int? type, int? pageSize, int? pageNum);
    int create(PmsProductAttributeParam pmsProductAttributeParam);
    int update(long? id, PmsProductAttributeParam productAttributeParam);
    PmsProductAttribute? getItem(long? id);
    int delete(List<long?> ids);
    List<ProductAttrInfo> getProductAttrInfo(long? productCategoryId);
}
