using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class OssCallbackResult
{
    public string? filename { get; set; }
    public string? size { get; set; }
    public string? mimeType { get; set; }
    public string? width { get; set; }
    public string? height { get; set; }

    public string? getFilename() => filename;
    public void setFilename(string? value) => filename = value;
    public string? getSize() => size;
    public void setSize(string? value) => size = value;
    public string? getMimeType() => mimeType;
    public void setMimeType(string? value) => mimeType = value;
    public string? getWidth() => width;
    public void setWidth(string? value) => width = value;
    public string? getHeight() => height;
    public void setHeight(string? value) => height = value;

    private static readonly JavaData<OssCallbackResult> Data = new("OssCallbackResult",
        ("filename", x => x.getFilename()),
        ("size", x => x.getSize()),
        ("mimeType", x => x.getMimeType()),
        ("width", x => x.getWidth()),
        ("height", x => x.getHeight()));

    protected virtual bool canEqual(object? other) => other is OssCallbackResult;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is OssCallbackResult other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}
