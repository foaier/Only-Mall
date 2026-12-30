namespace OnlyMall.Application.JavaCompat.Admin.dto;

using OnlyMall.Shared.Validation;

public sealed class UpdateAdminPasswordParam
{
    [JavaNotEmpty]
    public string? username { get; set; }
    [JavaNotEmpty]
    public string? oldPassword { get; set; }
    [JavaNotEmpty]
    public string? newPassword { get; set; }

    public string? getUsername() => username;
    public void setUsername(string? value) => username = value;
    public string? getOldPassword() => oldPassword;
    public void setOldPassword(string? value) => oldPassword = value;
    public string? getNewPassword() => newPassword;
    public void setNewPassword(string? value) => newPassword = value;
}
