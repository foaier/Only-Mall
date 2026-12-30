using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class OssCallbackParam
{
    public string? callbackUrl { get; set; }
    public string? callbackBody { get; set; }
    public string? callbackBodyType { get; set; }

    public string? getCallbackUrl() => callbackUrl;
    public void setCallbackUrl(string? value) => callbackUrl = value;
    public string? getCallbackBody() => callbackBody;
    public void setCallbackBody(string? value) => callbackBody = value;
    public string? getCallbackBodyType() => callbackBodyType;
    public void setCallbackBodyType(string? value) => callbackBodyType = value;

    private static readonly JavaData<OssCallbackParam> Data = new("OssCallbackParam",
        ("callbackUrl", x => x.getCallbackUrl()),
        ("callbackBody", x => x.getCallbackBody()),
        ("callbackBodyType", x => x.getCallbackBodyType()));

    protected virtual bool canEqual(object? other) => other is OssCallbackParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is OssCallbackParam other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}
