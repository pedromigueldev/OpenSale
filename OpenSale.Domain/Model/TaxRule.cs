using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record TaxRule(
    [property: Key]
    int TaxRuleId,

    [property: Column(TypeName = "text")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    string Description,

    [StringLength(1, ErrorMessage = "Tabela A deve ter 1 caractere")]
    string? OutboundIcmsOriginId,

    [StringLength(1, ErrorMessage = "Tabela A deve ter 1 caractere")]
    string? InboundIcmsOriginId,

    [StringLength(2, ErrorMessage = "Tabela B deve ter no máximo 2 caracteres")]
    string? OutboundIcmsCstId,

    [StringLength(2, ErrorMessage = "Tabela B deve ter no máximo 2 caracteres")]
    string? InboundIcmsCstId,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    decimal OutboundRate,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    decimal InboundRate,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CFOP de saída é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    [CfopIdValidation]
    string OutboundCfopId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CFOP de entrada é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    [CfopIdValidation]
    string InboundCfopId,

    [property: Column(TypeName = "varchar(4)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "CSOSN/CST de saída é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    string OutboundCsosn,

    [property: Column(TypeName = "varchar(4)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "CSOSN/CST de entrada é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    string InboundCsosn,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    decimal OutboundBaseReduction,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    decimal InboundBaseReduction
) : BaseModel;
