using OnlyMall.Shared.Serialization;
using OnlyMall.Application.JavaCompat.Admin.validator;
namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class PmsProductAttributeParam
{
    [System.ComponentModel.DataAnnotations.Required]
    public long? productAttributeCategoryId { get; set; }
    [OnlyMall.Shared.Validation.JavaNotEmpty]
    public string? name { get; set; }
    [FlagValidator("0", "1", "2")] public int? selectType { get; set; }
    [FlagValidator("0", "1")] public int? inputType { get; set; }
    public string? inputList { get; set; }
    public int? sort { get; set; }
    [FlagValidator("0", "1")] public int? filterType { get; set; }
    [FlagValidator("0", "1", "2")] public int? searchType { get; set; }
    [FlagValidator("0", "1")] public int? relatedStatus { get; set; }
    [FlagValidator("0", "1")] public int? handAddStatus { get; set; }
    [FlagValidator("0", "1")] public int? type { get; set; }

    public long? getProductAttributeCategoryId() => productAttributeCategoryId;
    public void setProductAttributeCategoryId(long? value) => productAttributeCategoryId = value;
    public string? getName() => name;
    public void setName(string? value) => name = value;
    public int? getSelectType() => selectType;
    public void setSelectType(int? value) => selectType = value;
    public int? getInputType() => inputType;
    public void setInputType(int? value) => inputType = value;
    public string? getInputList() => inputList;
    public void setInputList(string? value) => inputList = value;
    public int? getSort() => sort;
    public void setSort(int? value) => sort = value;
    public int? getFilterType() => filterType;
    public void setFilterType(int? value) => filterType = value;
    public int? getSearchType() => searchType;
    public void setSearchType(int? value) => searchType = value;
    public int? getRelatedStatus() => relatedStatus;
    public void setRelatedStatus(int? value) => relatedStatus = value;
    public int? getHandAddStatus() => handAddStatus;
    public void setHandAddStatus(int? value) => handAddStatus = value;
    public int? getType() => type;
    public void setType(int? value) => type = value;

    private static readonly JavaData<PmsProductAttributeParam> Data = new("PmsProductAttributeParam",
        ("productAttributeCategoryId", x => x.getProductAttributeCategoryId()),
        ("name", x => x.getName()),
        ("selectType", x => x.getSelectType()),
        ("inputType", x => x.getInputType()),
        ("inputList", x => x.getInputList()),
        ("sort", x => x.getSort()),
        ("filterType", x => x.getFilterType()),
        ("searchType", x => x.getSearchType()),
        ("relatedStatus", x => x.getRelatedStatus()),
        ("handAddStatus", x => x.getHandAddStatus()),
        ("type", x => x.getType()));

    protected virtual bool canEqual(object? other) => other is PmsProductAttributeParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is PmsProductAttributeParam other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}


