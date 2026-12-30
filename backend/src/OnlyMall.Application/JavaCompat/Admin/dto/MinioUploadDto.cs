using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class MinioUploadDto
{
    public string? url { get; set; }
    public string? name { get; set; }

    public string? getUrl() => url;
    public void setUrl(string? value) => url = value;
    public string? getName() => name;
    public void setName(string? value) => name = value;

    private static readonly JavaData<MinioUploadDto> Data = new("MinioUploadDto",
        ("url", x => x.getUrl()),
        ("name", x => x.getName()));

    protected virtual bool canEqual(object? other) => other is MinioUploadDto;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is MinioUploadDto other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
    public override string ToString() => toString();
}
