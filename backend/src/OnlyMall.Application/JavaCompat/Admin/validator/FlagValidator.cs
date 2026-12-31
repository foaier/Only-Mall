using System.ComponentModel.DataAnnotations;
namespace OnlyMall.Application.JavaCompat.Admin.validator;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class FlagValidator : ValidationAttribute, OnlyMall.Shared.Validation.IJavaFlagConstraint
{
    private readonly string[] values;
    public FlagValidator(params string[] values) { this.values = [.. values]; }
    public string[] value() => [.. values];
    public string message() => ErrorMessage ?? "flag is not found";
    public Type[] groups() => Array.Empty<Type>();
    public Type[] payload() => Array.Empty<Type>();
    public override bool IsValid(object? value) => value is null ||
        values.Contains(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture), StringComparer.Ordinal);
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
        => IsValid(value) ? ValidationResult.Success : new ValidationResult(ErrorMessage ?? "flag is not found", new[] { context.MemberName! });
}
