using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
public class RequiredWhenTypeAttribute : ValidationAttribute
{
    private readonly string _typeProperty;
    private readonly object _typeValue;

    public RequiredWhenTypeAttribute(string typeProperty, object typeValue)
    {
        _typeProperty = typeProperty;
        _typeValue = typeValue;
        ErrorMessage = $"O campo {{0}} é obrigatório quando {typeProperty} for {typeValue}.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var currentType = ValidationHelpers.GetPropertyValue(context, _typeProperty);
        if (!Equals(currentType, _typeValue)) return ValidationResult.Success;

        return ValidationHelpers.IsEmpty(value)
            ? ValidationHelpers.Error(this, context)
            : ValidationResult.Success;
    }
}
