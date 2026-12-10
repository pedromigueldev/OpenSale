using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.Extensions;
public class PasswordValidatorAttribute : ValidationAttribute
{
    public static bool IsValidPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        // At least 8 characters
        if (password.Length < 8)
            return false;

        // At least one special character
        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            return false;

        // At least one uppercase letter
        if (!password.Any(char.IsUpper))
            return false;

        // At least one number
        if (!password.Any(char.IsDigit))
            return false;

        return true;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return new ValidationResult("O campo Senha é obrigatório.");

        if (value is not string password)
            return new ValidationResult("Senha inválida.");

        if (string.IsNullOrWhiteSpace(password))
            return new ValidationResult("O campo Senha é obrigatório.");

        if (!IsValidPassword(password))
            return new ValidationResult("A senha deve ter pelo menos 8 caracteres, incluindo pelo menos uma letra maiúscula e um número.");

        return ValidationResult.Success!;
    }
}
