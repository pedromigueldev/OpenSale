using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;
public enum TaxIndicator
{
    [Description("Tributação Regular")]
    TRIBUTACAO_REGULAR,
    [Description("Crédito Presumido")]
    CREDITO_PRESUMIDO,
    [Description("Estorno de Crédito")]
    ESTORNO_DE_CREDITO
}
public enum EletronicFiscalDocument
{
    [Description("NFC-e")]
    NFCE,
    [Description("NF-e")]
    NFE
}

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
    public TaxIndicator TaxIndicator { get; set; }

    [Required(ErrorMessage = "O campo 'Documento Fiscal Eletrônico' é obrigatório.")]
    public EletronicFiscalDocument EletronicFiscalDocument { get; set; }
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

        if (CST is null || CSTId == Guid.Empty)
        {
            yield return new ValidationResult(
                "Necessário ter CST selecionado.",
                [nameof(CST)]
            );
        }
    }
}