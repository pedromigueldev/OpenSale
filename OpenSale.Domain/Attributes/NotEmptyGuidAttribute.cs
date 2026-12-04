using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class NotEmptyGuidAttribute : ValidationAttribute
{
    public NotEmptyGuidAttribute() => ErrorMessage = "O campo {0} é obrigatório.";

    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        value is Guid guid && guid != Guid.Empty
            ? ValidationResult.Success
            : ValidationHelpers.Error(this, context);
}
