using OnlyMall.Application.JavaCompat.Admin.validator;
using OnlyMall.Shared.Validation;
using System.ComponentModel.DataAnnotations;
namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class PmsProductCategoryParam
{
    public long? parentId { get; set; }
    [JavaNotEmpty]
    public string? name { get; set; }
    public string? productUnit { get; set; }
    [FlagValidator("0", "1", ErrorMessage = "状态只能为0或1")] public int? navStatus { get; set; }
    [FlagValidator("0", "1", ErrorMessage = "状态只能为0或1")] public int? showStatus { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "最小不能小于0")]
    public int? sort { get; set; }
    public string? icon { get; set; }
    public string? keywords { get; set; }
    public string? description { get; set; }
    public List<long?>? productAttributeIdList { get; set; }
}


