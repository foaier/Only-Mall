using OnlyMall.Shared.Serialization;
using OnlyMall.Application.JavaCompat.Admin.validator;
using OnlyMall.Shared.Validation;
using System.ComponentModel.DataAnnotations;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

/// <summary>品牌请求参数，对应 Java PmsBrandParam。</summary>
public class PmsBrandParam
{
    [JavaNotEmpty]
    public string? Name { get; set; }
    public string? FirstLetter { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "最小不能小于0")]
    public int? Sort { get; set; }
    [FlagValidator("0", "1", ErrorMessage = "厂家状态不正确")]
    public int? FactoryStatus { get; set; }
    [FlagValidator("0", "1", ErrorMessage = "显示状态不正确")]
    public int? ShowStatus { get; set; }
    [JavaNotEmpty]
    public string? Logo { get; set; }
    public string? BigPic { get; set; }
    public string? BrandStory { get; set; }

    public string? getName() => Name;
    public void setName(string? value) => Name = value;
    public string? getFirstLetter() => FirstLetter;
    public void setFirstLetter(string? value) => FirstLetter = value;
    public int? getSort() => Sort;
    public void setSort(int? value) => Sort = value;
    public int? getFactoryStatus() => FactoryStatus;
    public void setFactoryStatus(int? value) => FactoryStatus = value;
    public int? getShowStatus() => ShowStatus;
    public void setShowStatus(int? value) => ShowStatus = value;
    public string? getLogo() => Logo;
    public void setLogo(string? value) => Logo = value;
    public string? getBigPic() => BigPic;
    public void setBigPic(string? value) => BigPic = value;
    public string? getBrandStory() => BrandStory;
    public void setBrandStory(string? value) => BrandStory = value;

    private static readonly JavaData<PmsBrandParam> Data = new("PmsBrandParam",
        ("name", x => x.getName()),
        ("firstLetter", x => x.getFirstLetter()),
        ("sort", x => x.getSort()),
        ("factoryStatus", x => x.getFactoryStatus()),
        ("showStatus", x => x.getShowStatus()),
        ("logo", x => x.getLogo()),
        ("bigPic", x => x.getBigPic()),
        ("brandStory", x => x.getBrandStory()));

    protected virtual bool canEqual(object? other) => other is PmsBrandParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is PmsBrandParam other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}


