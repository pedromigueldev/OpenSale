using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;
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
    [Required(ErrorMessage = "O campo de tabela A é obrigatório.")]
    [Range(0, 99, ErrorMessage = "Tabela A deve estar entre 0 e 99")]
    public int? TableAId { get; set; }
    
    [Required(ErrorMessage = "O campo de tabela B é obrigatório.")]
    [Range(0, 99, ErrorMessage = "Tabela B deve estar entre 0 e 99")]
    public int? TableBId { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [MinLength(5, ErrorMessage = "A descrição deve ter no mínimo 5 caracteres.")]
    [MaxLength(200, ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "A redução da base de cálculo deve estar entre 0 e 100.")]
    public decimal TaxBaseReduction { get; set; }

    [Range(0, 100, ErrorMessage = "A redução da alíquota deve estar entre 0 e 100.")]
    public decimal TaxRateReduction { get; set; }

    [Required(ErrorMessage = "O campo 'Indicador de Tributação' é obrigatório.")]
    public TaxIndicator TaxIndicator { get; set; }

    [MinLength(1, ErrorMessage = "Selecione pelo menos um Documento Fiscal Eletrônico.")]
    public List<EletronicFiscalDocument> EletronicFiscalDocument { get; set; } = [];

    public TableADTO? TableADTO {
        get; set {
            field = value;
            TableAId = int.Parse($"{value?.Code ?? "0"}");
        }
    } = new ();
    public TableBDTO? TableBDTO {
        get; set {
            field = value;
            TableBId = int.Parse($"{value?.Code ?? "0"}");
        }
    } = new ();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        yield break;
    }
}