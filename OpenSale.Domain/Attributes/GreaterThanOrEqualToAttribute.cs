using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
public class GreaterThanOrEqualToAttribute : ValidationAttribute
{
    private readonly string _otherProperty;

    public GreaterThanOrEqualToAttribute(string otherProperty)
    {
        _otherProperty = otherProperty;
        ErrorMessage = $"O campo {{0}} deve ser maior ou igual a {otherProperty}.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var other = ValidationHelpers.GetPropertyValue(context, _otherProperty);
        if (ValidationHelpers.IsEmpty(value) || ValidationHelpers.IsEmpty(other))
            return ValidationResult.Success;

        return Comparer.Default.Compare(value, other) >= 0
            ? ValidationResult.Success
            : ValidationHelpers.Error(this, context);
    }
}
