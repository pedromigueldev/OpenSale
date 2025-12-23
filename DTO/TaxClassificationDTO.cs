using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class TaxClassificationDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'CST' é obrigatório.")]
    public Guid CSTId { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "A redução da base de cálculo deve estar entre 0 e 100.")]
    public decimal TaxBaseReduction { get; set; }

    [Range(0, 100, ErrorMessage = "A redução da alíquota deve estar entre 0 e 100.")]
    public decimal TaxRateReduction { get; set; }

    [Required(ErrorMessage = "O campo 'Indicador de Tributação' é obrigatório.")]
    [Range(0, int.MaxValue, ErrorMessage = "O indicador de tributação deve ser um número positivo.")]
    public int TaxIndicator { get; set; }

    [Required(ErrorMessage = "O campo 'Documento Fiscal Eletrônico' é obrigatório.")]
    [Range(0, int.MaxValue, ErrorMessage = "O documento fiscal eletrônico deve ser um número positivo.")]
    public int EletronicFiscalDocument { get; set; }
    public CSTDTO? CST { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TaxRateReduction > 0 && TaxBaseReduction == 0)
        {
            yield return new ValidationResult(
                "Quando há redução de alíquota, geralmente há também redução da base de cálculo.",
                [nameof(TaxRateReduction), nameof(TaxBaseReduction)]
            );
        }

        if (TaxIndicator < 0 || TaxIndicator > 9)
        {
            yield return new ValidationResult(
                "O indicador de tributação deve estar entre 0 e 9.",
                [nameof(TaxIndicator)]
            );
        }

        var validEFDCodes = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
        if (!validEFDCodes.Contains(EletronicFiscalDocument))
        {
            yield return new ValidationResult(
                "Código de documento fiscal eletrônico inválido. Valores permitidos: 0 a 8.",
                [nameof(EletronicFiscalDocument)]
            );
        }
    }
}