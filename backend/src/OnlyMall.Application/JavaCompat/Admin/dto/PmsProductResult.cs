namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class PmsProductResult : PmsProductParam
{
    public long? cateParentId { get; set; }

    public long? getCateParentId() => cateParentId;
    public void setCateParentId(long? value) => cateParentId = value;
}

