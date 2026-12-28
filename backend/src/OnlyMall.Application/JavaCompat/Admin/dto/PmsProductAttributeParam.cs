using OnlyMall.Application.JavaCompat.Admin.validator;
namespace OnlyMall.Application.JavaCompat.Admin.dto;

public sealed class PmsProductAttributeParam
{
    [System.ComponentModel.DataAnnotations.Required]
    public long? productAttributeCategoryId { get; set; }
    [OnlyMall.Shared.Validation.JavaNotEmpty]
    public string? name { get; set; }
    [FlagValidator("0", "1", "2")] public int? selectType { get; set; }
    [FlagValidator("0", "1")] public int? inputType { get; set; }
    public string? inputList { get; set; }
    public int? sort { get; set; }
    [FlagValidator("0", "1")] public int? filterType { get; set; }
    [FlagValidator("0", "1", "2")] public int? searchType { get; set; }
    [FlagValidator("0", "1")] public int? relatedStatus { get; set; }
    [FlagValidator("0", "1")] public int? handAddStatus { get; set; }
    [FlagValidator("0", "1")] public int? type { get; set; }
}


