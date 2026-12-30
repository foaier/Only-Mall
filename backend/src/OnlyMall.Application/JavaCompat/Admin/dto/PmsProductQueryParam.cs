using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class PmsProductQueryParam
{
    public int? publishStatus { get; set; }
    public int? verifyStatus { get; set; }
    public string? keyword { get; set; }
    public string? productSn { get; set; }
    public long? productCategoryId { get; set; }
    public long? brandId { get; set; }

    public int? getPublishStatus() => publishStatus;
    public void setPublishStatus(int? value) => publishStatus = value;
    public int? getVerifyStatus() => verifyStatus;
    public void setVerifyStatus(int? value) => verifyStatus = value;
    public string? getKeyword() => keyword;
    public void setKeyword(string? value) => keyword = value;
    public string? getProductSn() => productSn;
    public void setProductSn(string? value) => productSn = value;
    public long? getProductCategoryId() => productCategoryId;
    public void setProductCategoryId(long? value) => productCategoryId = value;
    public long? getBrandId() => brandId;
    public void setBrandId(long? value) => brandId = value;

    private static readonly JavaData<PmsProductQueryParam> Data = new("PmsProductQueryParam",
        ("publishStatus", x => x.getPublishStatus()),
        ("verifyStatus", x => x.getVerifyStatus()),
        ("keyword", x => x.getKeyword()),
        ("productSn", x => x.getProductSn()),
        ("productCategoryId", x => x.getProductCategoryId()),
        ("brandId", x => x.getBrandId()));

    protected virtual bool canEqual(object? other) => other is PmsProductQueryParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is PmsProductQueryParam other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}

