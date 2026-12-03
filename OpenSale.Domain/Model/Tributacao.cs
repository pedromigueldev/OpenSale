using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Tributacao(
    [property: Key]
    int TributacaoId,

    [property: Column(TypeName = "text")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    string Descricao,

    [StringLength(1, ErrorMessage = "Tabela A deve ter 1 caractere")]
    string? TabelaASaidaId,

    [StringLength(1, ErrorMessage = "Tabela A deve ter 1 caractere")]
    string? TabelaAEntradaId,

    [StringLength(2, ErrorMessage = "Tabela B deve ter no máximo 2 caracteres")]
    string? TabelaBSaidaId,

    [StringLength(2, ErrorMessage = "Tabela B deve ter no máximo 2 caracteres")]
    string? TabelaBEntradaId,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    decimal AliquotaSaida,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    decimal AliquotaEntrada,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CFOP de saída é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    [CfopIdValidation]
    string CfopSaidaId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CFOP de entrada é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    [CfopIdValidation]
    string CfopEntradaId,

    [property: Column(TypeName = "varchar(4)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "CSOSN/CST de saída é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    string CsosnSaida,

    [property: Column(TypeName = "varchar(4)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "CSOSN/CST de entrada é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    string CsosnEntrada,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    decimal AliquotaReducaoSaida,

    [property: Column(TypeName = "numeric(7,4)")]
    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    decimal AliquotaReducaoEntrada
) : BaseModel;
