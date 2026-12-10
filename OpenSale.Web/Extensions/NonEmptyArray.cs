
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.Extensions;
public sealed class NonEmptyArrayAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IList array)
        {
            if (array.GetEnumerator().MoveNext())
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(
                ErrorMessage ?? $"O campo '{validationContext.DisplayName}' precisa de ao menos 1 elemento.",
                [validationContext.DisplayName]
            );
        }

        throw new InvalidOperationException("Cannot use with non array fields");
    }
}