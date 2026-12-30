namespace OnlyMall.Application.JavaCompat.Admin.dto;

using OnlyMall.Shared.Validation;

public sealed class UmsAdminParam
{
    [JavaNotEmpty]
    public string? username { get; set; }
    [JavaNotEmpty]
    public string? password { get; set; }
    public string? icon { get; set; }
    [JavaEmail]
    public string? email { get; set; }
    public string? nickName { get; set; }
    public string? note { get; set; }

    public string? getUsername() => username;
    public void setUsername(string? value) => username = value;
    public string? getPassword() => password;
    public void setPassword(string? value) => password = value;
    public string? getIcon() => icon;
    public void setIcon(string? value) => icon = value;
    public string? getEmail() => email;
    public void setEmail(string? value) => email = value;
    public string? getNickName() => nickName;
    public void setNickName(string? value) => nickName = value;
    public string? getNote() => note;
    public void setNote(string? value) => note = value;
}
