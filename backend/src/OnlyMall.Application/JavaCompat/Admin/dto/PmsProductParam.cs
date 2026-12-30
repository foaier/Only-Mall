using OnlyMall.Shared.Serialization;
using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class PmsProductParam : PmsProduct
{
    public List<PmsProductLadder>? productLadderList { get; set; }
    public List<PmsProductFullReduction>? productFullReductionList { get; set; }
    public List<PmsMemberPrice>? memberPriceList { get; set; }
    public List<PmsSkuStock>? skuStockList { get; set; }
    public List<PmsProductAttributeValue>? productAttributeValueList { get; set; }
    public List<CmsSubjectProductRelation>? subjectProductRelationList { get; set; }
    public List<CmsPrefrenceAreaProductRelation>? prefrenceAreaProductRelationList { get; set; }

    public List<PmsProductLadder>? getProductLadderList() => productLadderList;
    public void setProductLadderList(List<PmsProductLadder>? value) => productLadderList = value;
    public List<PmsProductFullReduction>? getProductFullReductionList() => productFullReductionList;
    public void setProductFullReductionList(List<PmsProductFullReduction>? value) => productFullReductionList = value;
    public List<PmsMemberPrice>? getMemberPriceList() => memberPriceList;
    public void setMemberPriceList(List<PmsMemberPrice>? value) => memberPriceList = value;
    public List<PmsSkuStock>? getSkuStockList() => skuStockList;
    public void setSkuStockList(List<PmsSkuStock>? value) => skuStockList = value;
    public List<PmsProductAttributeValue>? getProductAttributeValueList() => productAttributeValueList;
    public void setProductAttributeValueList(List<PmsProductAttributeValue>? value) => productAttributeValueList = value;
    public List<CmsSubjectProductRelation>? getSubjectProductRelationList() => subjectProductRelationList;
    public void setSubjectProductRelationList(List<CmsSubjectProductRelation>? value) => subjectProductRelationList = value;
    public List<CmsPrefrenceAreaProductRelation>? getPrefrenceAreaProductRelationList() => prefrenceAreaProductRelationList;
    public void setPrefrenceAreaProductRelationList(List<CmsPrefrenceAreaProductRelation>? value) => prefrenceAreaProductRelationList = value;

    private static readonly JavaData<PmsProductParam> Data = new("PmsProductParam",
        ("productLadderList", x => x.getProductLadderList()),
        ("productFullReductionList", x => x.getProductFullReductionList()),
        ("memberPriceList", x => x.getMemberPriceList()),
        ("skuStockList", x => x.getSkuStockList()),
        ("productAttributeValueList", x => x.getProductAttributeValueList()),
        ("subjectProductRelationList", x => x.getSubjectProductRelationList()),
        ("prefrenceAreaProductRelationList", x => x.getPrefrenceAreaProductRelationList()));

    protected virtual bool canEqual(object? other) => other is PmsProductParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is PmsProductParam other && other.canEqual(this) && Data.Same(this, other);
    public override int hashCode() => Data.Hash(this);
    public override string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}

