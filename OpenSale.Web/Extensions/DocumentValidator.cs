using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.Extensions;

public class DocumentValidatorAttribute : ValidationAttribute
{
    public static bool IsValidCPF(string document)
    {
        if (string.IsNullOrWhiteSpace(document))
            return false;

        document = document.Replace(".", "").Replace("-", "").Trim();

        if (document.Length != 11)
            return false;

        var invalids = new[]
        {
            "00000000000", "11111111111", "22222222222", "33333333333",
            "44444444444", "55555555555", "66666666666",
            "77777777777", "88888888888", "99999999999"
        };
        if (invalids.Contains(document))
            return false;

        int sum = 0;
        for (int i = 0; i < 9; i++)
            sum += (document[i] - '0') * (10 - i);

        int remainder = sum % 11;
        int digit1 = remainder < 2 ? 0 : 11 - remainder;

        if (digit1 != (document[9] - '0'))
            return false;

        sum = 0;
        for (int i = 0; i < 10; i++)
            sum += (document[i] - '0') * (11 - i);

        remainder = sum % 11;
        int digit2 = remainder < 2 ? 0 : 11 - remainder;

        if (digit2 != (document[10] - '0'))
            return false;

        return true;
    }

    public static bool IsValidCNPJ(string cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return false;

        cnpj = cnpj.Replace(".", "").Replace("/", "").Replace("-", "").Trim();

        if (cnpj.Length != 14)
            return false;

        var invalids = new[]
        {
            "00000000000000", "11111111111111", "22222222222222",
            "33333333333333", "44444444444444", "55555555555555",
            "66666666666666", "77777777777777", "88888888888888",
            "99999999999999"
        };
        if (invalids.Contains(cnpj))
            return false;

        int[] multiplicador1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        string temp = cnpj[..12];
        int soma = 0;

        for (int i = 0; i < 12; i++)
            soma += (temp[i] - '0') * multiplicador1[i];

        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;

        temp += digito1;
        soma = 0;

        for (int i = 0; i < 13; i++)
            soma += (temp[i] - '0') * multiplicador2[i];

        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;

        return cnpj.EndsWith($"{digito1}{digito2}");
    }

    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success!;

        if (value is not string document)
            return new ValidationResult("Documento inválido.");

        if (string.IsNullOrWhiteSpace(document))
            return new ValidationResult("Documento inválido.");

        // Remover máscara
        var clean = document.Replace(".", "")
                            .Replace("-", "")
                            .Replace("/", "")
                            .Trim();


        if (clean.Length == 11)
        {
            if (!IsValidCPF(clean))
                return new ValidationResult("CPF inválido.");
        } else if (clean.Length == 14)
        {
            if (!IsValidCNPJ(clean))
                return new ValidationResult("CNPJ inválido.");
        } else {        
            System.Console.WriteLine(clean);
            return new ValidationResult("Documento deve ser CPF ou CNPJ válido.");
        }

        return ValidationResult.Success!;
    }
}
