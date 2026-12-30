using OnlyMall.Domain.JavaCompat.Models.model;

namespace OnlyMall.Application.JavaCompat.Admin.bo;

/// <summary>
/// Java casts the Redis value to a List without inspecting its elements. Retain the
/// untyped items until a consumer enumerates the permissions, including their order.
/// </summary>
public sealed class CachedResourceList(List<object?> items)
    : List<UmsResource>(items.Select(item => (item as UmsResource)!))
{
    public IReadOnlyList<object?> Items { get; } = items;
}
