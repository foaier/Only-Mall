using System.ComponentModel.DataAnnotations;
namespace OnlyMall.Application.JavaCompat.Admin.validator;

public sealed class FlagValidatorClass
{
    private string[] values = null!;
    public void initialize(FlagValidator flagValidator) => values = flagValidator.value();
    public bool isValid(int? value, ValidationContext? constraintValidatorContext = null)
    {
        if (value is null) return true;
        var text = value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        foreach (var allowed in values)
            if (allowed == text) return true;
        return false;
    }
}

