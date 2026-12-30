using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public class OssPolicyResult
{
    public string? accessKeyId { get; set; }
    public string? policy { get; set; }
    public string? signature { get; set; }
    public string? dir { get; set; }
    public string? host { get; set; }
    public string? callback { get; set; }

    public string? getAccessKeyId() => accessKeyId;
    public void setAccessKeyId(string? value) => accessKeyId = value;
    public string? getPolicy() => policy;
    public void setPolicy(string? value) => policy = value;
    public string? getSignature() => signature;
    public void setSignature(string? value) => signature = value;
    public string? getDir() => dir;
    public void setDir(string? value) => dir = value;
    public string? getHost() => host;
    public void setHost(string? value) => host = value;
    public string? getCallback() => callback;
    public void setCallback(string? value) => callback = value;

    private static readonly JavaData<OssPolicyResult> Data = new("OssPolicyResult",
        ("accessKeyId", x => x.getAccessKeyId()),
        ("policy", x => x.getPolicy()),
        ("signature", x => x.getSignature()),
        ("dir", x => x.getDir()),
        ("host", x => x.getHost()),
        ("callback", x => x.getCallback()));

    protected virtual bool canEqual(object? other) => other is OssPolicyResult;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is OssPolicyResult other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    // Keep sensitive values limited to an explicit Java toString() call.
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
}
