using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record TaxClassificationDto(
    int TaxClassificationId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo de tabela A é obrigatório.")]
    [StringLength(1, ErrorMessage = "Tabela A deve ter 1 caractere.")]
    string IcmsOriginId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo de tabela B é obrigatório.")]
    [StringLength(2, ErrorMessage = "Tabela B deve ter no máximo 2 caracteres.")]
    string IcmsCstId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "A descrição deve ter entre 5 e 200 caracteres.")]
    string Description,

    [Range(0, 100, ErrorMessage = "A redução da base de cálculo deve estar entre 0 e 100.")]
    decimal TaxBaseReduction,

    [Range(0, 100, ErrorMessage = "A redução da alíquota deve estar entre 0 e 100.")]
    decimal TaxRateReduction,

    [EnumDataType(typeof(TaxIndicator), ErrorMessage = "O campo 'Indicador de Tributação' é inválido.")]
    TaxIndicator TaxIndicator,

    [MinLength(1, ErrorMessage = "Selecione pelo menos um Documento Fiscal Eletrônico.")]
    ICollection<EletronicFiscalDocument> EletronicFiscalDocument
);

public static partial class ModelMapper
{
    public static Result<TaxClassification, List<ValidationResult>> ToDomain(this TaxClassificationDto self)
    {
        return TaxClassification.Create(
            self.TaxClassificationId,
            self.IcmsOriginId,
            self.IcmsCstId,
            self.Description,
            self.TaxBaseReduction,
            self.TaxRateReduction,
            self.TaxIndicator,
            self.EletronicFiscalDocument);
    }

    public static TaxClassificationDto ToDto(this TaxClassification self) => new(
        self.TaxClassificationId,
        self.IcmsOriginId,
        self.IcmsCstId,
        self.Description,
        self.TaxBaseReduction,
        self.TaxRateReduction,
        self.TaxIndicator,
        self.EletronicFiscalDocument);
}
