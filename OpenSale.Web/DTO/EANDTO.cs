using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;
public class EANDTO : BaseDTO, IValidatableObject
{
    [StringLength(14, MinimumLength = 8, ErrorMessage = "O campo 'Código EAN' deve ter entre 8 e 14 caracteres.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "O código EAN deve conter apenas números.")]
    public string EANString { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Fator' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O fator deve ser maior ou igual a 0.")]
    public decimal Factor { get; set; }

    [Required(ErrorMessage = "O campo 'Validade Fiscal' é obrigatório.")]
    public bool IsTaxValid { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(EANString))
        {
            if (EANString.Length != 8 && EANString.Length != 13 && EANString.Length != 14)
            {
                yield return new ValidationResult(
                    "O código EAN deve ter 8 (EAN-8), 13 (EAN-13) ou 14 dígitos.",
                    [nameof(EANString)]
                );
            }

            if (EANString.Length == 13 && !IsValidEAN13Checksum(EANString))
            {
                yield return new ValidationResult(
                    "O código EAN-13 possui um dígito verificador inválido.",
                    [nameof(EANString)]
                );
            }

            if (EANString.Length == 8 && !IsValidEAN8Checksum(EANString))
            {
                yield return new ValidationResult(
                    "O código EAN-8 possui um dígito verificador inválido.",
                    [nameof(EANString)]
                );
            }
        }
    }

    public static bool IsValidEAN13Checksum(string ean)
    {
        if (ean.Length != 13 || !ean.All(char.IsDigit))
            return false;

        int sum = 0;
        for (int i = 0; i < 12; i++)
        {
            int digit = ean[i] - '0';
            sum += (i % 2 == 0) ? digit : digit * 3;
        }

        int checksum = (10 - (sum % 10)) % 10;
        return checksum == (ean[12] - '0');
    }

    public static bool IsValidEAN8Checksum(string ean)
    {
        if (ean.Length != 8 || !ean.All(char.IsDigit))
            return false;

        int sum = 0;
        for (int i = 0; i < 7; i++)
        {
            int digit = ean[i] - '0';
            sum += (i % 2 == 0) ? digit * 3 : digit;
        }

        int checksum = (10 - (sum % 10)) % 10;
        return checksum == (ean[7] - '0');
    }
}