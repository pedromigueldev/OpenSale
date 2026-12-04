using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public class CfopIdValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not string id || id.Length == 0) return ValidationResult.Success;

        var members = ValidationHelpers.MemberNames(context);

        if (!char.IsDigit(id[0]))
            return new ValidationResult("Primeiro dígito deve ser numérico.", members);

        if (id[0] is '0' or '4' or '8' or '9')
            return new ValidationResult("Primeiro dígito deve ser 1, 2, 3 (entrada) ou 5, 6, 7 (saída).", members);

        if (id.Length >= 2 && !char.IsDigit(id[1]))
            return new ValidationResult("Segundo dígito deve ser numérico.", members);

        return ValidationResult.Success;
    }
}
