using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class ProductAttrInfo
{
    public long? attributeId { get; set; }
    public long? attributeCategoryId { get; set; }

    public long? getAttributeId() => attributeId;
    public void setAttributeId(long? value) => attributeId = value;
    public long? getAttributeCategoryId() => attributeCategoryId;
    public void setAttributeCategoryId(long? value) => attributeCategoryId = value;

    private static readonly JavaData<ProductAttrInfo> Data = new("ProductAttrInfo",
        ("attributeId", x => x.getAttributeId()),
        ("attributeCategoryId", x => x.getAttributeCategoryId()));

    protected virtual bool canEqual(object? other) => other is ProductAttrInfo;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is ProductAttrInfo other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}
