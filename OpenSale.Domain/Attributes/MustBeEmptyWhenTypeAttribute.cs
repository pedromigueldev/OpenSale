using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
public class MustBeEmptyWhenTypeAttribute : ValidationAttribute
{
    private readonly string _typeProperty;
    private readonly object _typeValue;

    public MustBeEmptyWhenTypeAttribute(string typeProperty, object typeValue)
    {
        _typeProperty = typeProperty;
        _typeValue = typeValue;
        ErrorMessage = $"O campo {{0}} deve estar vazio quando {typeProperty} for {typeValue}.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var currentType = ValidationHelpers.GetPropertyValue(context, _typeProperty);
        if (!Equals(currentType, _typeValue)) return ValidationResult.Success;

        return ValidationHelpers.IsEmpty(value)
            ? ValidationResult.Success
            : ValidationHelpers.Error(this, context);
    }
}
