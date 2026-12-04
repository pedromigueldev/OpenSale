using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public class AllowedEnumValuesAttribute : ValidationAttribute
{
    private readonly object[] _allowedValues;

    public AllowedEnumValuesAttribute(params object[] allowedValues)
    {
        _allowedValues = allowedValues;
        ErrorMessage = "Valor inválido para {0}.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        value is not null && _allowedValues.Contains(value)
            ? ValidationResult.Success
            : ValidationHelpers.Error(this, context);
}
