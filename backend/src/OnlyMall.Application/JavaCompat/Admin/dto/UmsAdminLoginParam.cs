using OnlyMall.Shared.Serialization;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

using OnlyMall.Shared.Validation;

public class UmsAdminLoginParam
{
    [JavaNotEmpty]
    public string? username { get; set; }
    [JavaNotEmpty]
    public string? password { get; set; }

    public string? getUsername() => username;
    public void setUsername(string? value) => username = value;
    public string? getPassword() => password;
    public void setPassword(string? value) => password = value;

    private static readonly JavaData<UmsAdminLoginParam> Data = new("UmsAdminLoginParam",
        ("username", x => x.getUsername()),
        ("password", x => x.getPassword()));

    protected virtual bool canEqual(object? other) => other is UmsAdminLoginParam;
    public bool equals(object? o) => ReferenceEquals(this, o)
        || o is UmsAdminLoginParam other && other.canEqual(this) && Data.Same(this, other);
    public int hashCode() => Data.Hash(this);
    // Keep sensitive values limited to an explicit Java toString() call.
    public string toString() => Data.Text(this);
    public override bool Equals(object? obj) => equals(obj);
    public override int GetHashCode() => hashCode();
}
