using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

internal static class ValidationHelpers
{
    public static object? GetPropertyValue(ValidationContext context, string propertyName)
    {
        var property = context.ObjectType.GetProperty(propertyName)
            ?? throw new InvalidOperationException(
                $"Propriedade '{propertyName}' não encontrada em '{context.ObjectType.Name}'.");

        return property.GetValue(context.ObjectInstance);
    }

    public static bool IsEmpty(object? value) => value switch
    {
        null => true,
        string text => string.IsNullOrWhiteSpace(text),
        Guid guid => guid == Guid.Empty,
        DateTime date => date == default,
        int number => number == 0,
        long number => number == 0,
        decimal number => number == 0,
        double number => number == 0,
        float number => number == 0,
        ICollection collection => collection.Count == 0,
        _ => false
    };

    public static string[] MemberNames(ValidationContext context) =>
        context.MemberName is { } member ? [member] : [];

    public static ValidationResult Error(ValidationAttribute attribute, ValidationContext context) =>
        new(attribute.FormatErrorMessage(context.DisplayName), MemberNames(context));
}
