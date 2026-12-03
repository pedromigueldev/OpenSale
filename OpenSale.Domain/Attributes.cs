
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class RequiredWhenTypeAttribute : ValidationAttribute
{
    private readonly string _typeProperty;
    private readonly object _typeValue;
    private readonly string _targetProperty;
    private readonly string _displayProperty;

    public RequiredWhenTypeAttribute(
        string typeProperty,
        object typeValue,
        string targetProperty,
        string displayProperty,
        string errorMessage)
    {
        _typeProperty = typeProperty;
        _typeValue = typeValue;
        _targetProperty = targetProperty;
        _displayProperty = displayProperty;
        ErrorMessage = errorMessage;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var typeProp = context.ObjectType.GetProperty(_typeProperty);
        var targetProp = context.ObjectType.GetProperty(_targetProperty);
        if (typeProp is null || targetProp is null) return ValidationResult.Success;

        var currentType = typeProp.GetValue(value);
        if (!Equals(currentType, _typeValue))
            return ValidationResult.Success;

        var targetValue = targetProp.GetValue(value);
        var isEmpty = targetValue is null;

        if (isEmpty)
            return new ValidationResult(
                ErrorMessage,
                [_targetProperty, _displayProperty]);

        return ValidationResult.Success;
    }
}


[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class AllowedEnumValuesAttribute : ValidationAttribute
{
    private readonly string _propertyName;
    private readonly object[] _allowedValues;

    public AllowedEnumValuesAttribute(string propertyName, params object[] allowedValues)
    {
        _propertyName = propertyName;
        _allowedValues = allowedValues;
        ErrorMessage = $"Valor inválido para {propertyName}";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var prop = context.ObjectType.GetProperty(_propertyName);
        if (prop is null) return ValidationResult.Success;

        var actual = prop.GetValue(value);
        if (actual is not null && _allowedValues.Contains(actual))
            return ValidationResult.Success;

        return new ValidationResult(
            FormatErrorMessage(context.DisplayName),
            [_propertyName]);
    }
}

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class MustBeEmptyWhenTypeAttribute : ValidationAttribute
{
    private readonly string _typeProperty;
    private readonly object _typeValue;
    private readonly string _targetProperty;
    private readonly string _displayProperty;

    public MustBeEmptyWhenTypeAttribute(
        string typeProperty,
        object typeValue,
        string targetProperty,
        string displayProperty,
        string errorMessage)
    {
        _typeProperty = typeProperty;
        _typeValue = typeValue;
        _targetProperty = targetProperty;
        _displayProperty = displayProperty;
        ErrorMessage = errorMessage;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var typeProp = context.ObjectType.GetProperty(_typeProperty);
        var targetProp = context.ObjectType.GetProperty(_targetProperty);
        if (typeProp is null || targetProp is null) return ValidationResult.Success;

        var currentType = typeProp.GetValue(value);
        if (!Equals(currentType, _typeValue))
            return ValidationResult.Success;

        var targetValue = targetProp.GetValue(value);
        var isEmpty = targetValue is Guid g ? g == Guid.Empty
                    : targetValue is string s ? string.IsNullOrWhiteSpace(s)
                    : targetValue is null;

        if (!isEmpty)
            return new ValidationResult(
                ErrorMessage,
                new[] { _targetProperty, _displayProperty });

        return ValidationResult.Success;
    }
}