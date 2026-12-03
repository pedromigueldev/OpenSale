using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Attributes;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public class EanAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not string ean || ean.Length == 0) return ValidationResult.Success;

        var members = ValidationHelpers.MemberNames(context);

        if (!ean.All(char.IsDigit))
            return new ValidationResult("O código EAN deve conter apenas números.", members);

        if (ean.Length is not (8 or 13 or 14))
            return new ValidationResult("O código EAN deve ter 8, 13 ou 14 dígitos.", members);

        if (ean.Length is 8 or 13 && !HasValidCheckDigit(ean))
            return new ValidationResult($"Dígito verificador do EAN-{ean.Length} inválido.", members);

        return ValidationResult.Success;
    }

    private static bool HasValidCheckDigit(string ean)
    {
        var sum = 0;
        for (var i = ean.Length - 2; i >= 0; i--)
        {
            var digit = ean[i] - '0';
            sum += (ean.Length - 2 - i) % 2 == 0 ? digit * 3 : digit;
        }

        return (10 - sum % 10) % 10 == ean[^1] - '0';
    }
}
