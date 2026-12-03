using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record TributacaoDto(
    int TributacaoId,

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

    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    decimal AliquotaSaida,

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

    [Required(AllowEmptyStrings = false, ErrorMessage = "CSOSN/CST de saída é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    string CsosnSaida,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CSOSN/CST de entrada é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    string CsosnEntrada,

    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    decimal AliquotaReducaoSaida,

    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    decimal AliquotaReducaoEntrada
);

public static partial class ModelMapper
{
    public static Result<Tributacao, List<ValidationResult>> ToDomain(this TributacaoDto self)
    {
        return Tributacao.Create(
            self.TributacaoId,
            self.Descricao,
            self.TabelaASaidaId,
            self.TabelaAEntradaId,
            self.TabelaBSaidaId,
            self.TabelaBEntradaId,
            self.AliquotaSaida,
            self.AliquotaEntrada,
            self.CfopSaidaId,
            self.CfopEntradaId,
            self.CsosnSaida,
            self.CsosnEntrada,
            self.AliquotaReducaoSaida,
            self.AliquotaReducaoEntrada);
    }

    public static TributacaoDto ToDto(this Tributacao self) => new(
        self.TributacaoId,
        self.Descricao,
        self.TabelaASaidaId,
        self.TabelaAEntradaId,
        self.TabelaBSaidaId,
        self.TabelaBEntradaId,
        self.AliquotaSaida,
        self.AliquotaEntrada,
        self.CfopSaidaId,
        self.CfopEntradaId,
        self.CsosnSaida,
        self.CsosnEntrada,
        self.AliquotaReducaoSaida,
        self.AliquotaReducaoEntrada);
}
