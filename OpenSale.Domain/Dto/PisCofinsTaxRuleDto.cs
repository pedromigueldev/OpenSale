using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record PisCofinsTaxRuleDto(
    int PisCofinsTaxRuleId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    string Description,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST PIS Saída é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST PIS Saída deve ser um código válido (01-09, 49-99)")]
    string OutboundPisCstId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST PIS Entrada é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST PIS Entrada deve ser um código válido (01-09, 49-99)")]
    string InboundPisCstId,

    [Range(0, 99.9999, ErrorMessage = "Alíquota PIS Saída deve estar entre 0% e 99,9999%")]
    decimal OutboundPisRate,

    [Range(0, 99.9999, ErrorMessage = "Alíquota PIS Entrada deve estar entre 0% e 99,9999%")]
    decimal InboundPisRate,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST COFINS Saída é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST COFINS Saída deve ser um código válido (01-09, 49-99)")]
    string OutboundCofinsCstId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST COFINS Entrada é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST COFINS Entrada deve ser um código válido (01-09, 49-99)")]
    string InboundCofinsCstId,

    [Range(0, 99.9999, ErrorMessage = "Alíquota COFINS Saída deve estar entre 0% e 99,9999%")]
    decimal OutboundCofinsRate,

    [Range(0, 99.9999, ErrorMessage = "Alíquota COFINS Entrada deve estar entre 0% e 99,9999%")]
    decimal InboundCofinsRate
);

public static partial class ModelMapper
{
    public static Result<PisCofinsTaxRule, List<ValidationResult>> ToDomain(this PisCofinsTaxRuleDto self)
    {
        return PisCofinsTaxRule.Create(
            self.PisCofinsTaxRuleId,
            self.Description,
            self.OutboundPisCstId,
            self.InboundPisCstId,
            self.OutboundPisRate,
            self.InboundPisRate,
            self.OutboundCofinsCstId,
            self.InboundCofinsCstId,
            self.OutboundCofinsRate,
            self.InboundCofinsRate);
    }

    public static PisCofinsTaxRuleDto ToDto(this PisCofinsTaxRule self) => new(
        self.PisCofinsTaxRuleId,
        self.Description,
        self.OutboundPisCstId,
        self.InboundPisCstId,
        self.OutboundPisRate,
        self.InboundPisRate,
        self.OutboundCofinsCstId,
        self.InboundCofinsCstId,
        self.OutboundCofinsRate,
        self.InboundCofinsRate);
}
