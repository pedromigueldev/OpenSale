
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.Extensions;
public sealed class NotEmptyGuidAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is Guid guid)
        {
            if (guid != Guid.Empty)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(
                ErrorMessage ?? $"O campo '{validationContext.DisplayName}' é obrigatório.",
                [validationContext.DisplayName]
            );
        }

        throw new InvalidOperationException("Cannot use with non Guid fields");
    }
}