using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class UmsMenuNode : UmsMenu
{
    public List<UmsMenuNode>? children { get; set; }

    public List<UmsMenuNode>? getChildren() => children;
    public void setChildren(List<UmsMenuNode>? value) => children = value;
}
