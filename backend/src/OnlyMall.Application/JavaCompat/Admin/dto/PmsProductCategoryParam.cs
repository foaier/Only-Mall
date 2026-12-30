using OnlyMall.Shared.Serialization;
using OnlyMall.Application.JavaCompat.Admin.validator;
using OnlyMall.Shared.Validation;
using System.ComponentModel.DataAnnotations;
namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class PmsProductCategoryParam
{
    public long? parentId { get; set; }
    [JavaNotEmpty]
    public string? name { get; set; }
    public string? productUnit { get; set; }
    [FlagValidator("0", "1", ErrorMessage = "状态只能为0或1")] public int? navStatus { get; set; }
    [FlagValidator("0", "1", ErrorMessage = "状态只能为0或1")] public int? showStatus { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "最小不能小于0")]
    public int? sort { get; set; }
    public string? icon { get; set; }
    public string? keywords { get; set; }
    public string? description { get; set; }
    public List<long?>? productAttributeIdList { get; set; }

    public long? getParentId() => parentId;
    public void setParentId(long? value) => parentId = value;
    public string? getName() => name;
    public void setName(string? value) => name = value;
    public string? getProductUnit() => productUnit;
    public void setProductUnit(string? value) => productUnit = value;
    public int? getNavStatus() => navStatus;
    public void setNavStatus(int? value) => navStatus = value;
    public int? getShowStatus() => showStatus;
    public void setShowStatus(int? value) => showStatus = value;
    public int? getSort() => sort;
    public void setSort(int? value) => sort = value;
    public string? getIcon() => icon;
    public void setIcon(string? value) => icon = value;
    public string? getKeywords() => keywords;
    public void setKeywords(string? value) => keywords = value;
    public string? getDescription() => description;
    public void setDescription(string? value) => description = value;
    public List<long?>? getProductAttributeIdList() => productAttributeIdList;
    public void setProductAttributeIdList(List<long?>? value) => productAttributeIdList = value;

    private static readonly JavaData<PmsProductCategoryParam> Data = new("PmsProductCategoryParam",
        ("parentId", x => x.getParentId()),
        ("name", x => x.getName()),
        ("productUnit", x => x.getProductUnit()),
        ("navStatus", x => x.getNavStatus()),
        ("showStatus", x => x.getShowStatus()),
        ("sort", x => x.getSort()),
        ("icon", x => x.getIcon()),
        ("keywords", x => x.getKeywords()),
        ("description", x => x.getDescription()),
        ("productAttributeIdList", x => x.getProductAttributeIdList()));

    protected virtual bool canEqual(object? other) => other is PmsProductCategoryParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is PmsProductCategoryParam other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}


