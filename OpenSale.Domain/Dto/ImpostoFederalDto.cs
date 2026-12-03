using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record ImpostoFederalDto(
    int ImpostoFederalId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    string Descricao,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST PIS Saída é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST PIS Saída deve ser um código válido (01-09, 49-99)")]
    string CstPisSaidaId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST PIS Entrada é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST PIS Entrada deve ser um código válido (01-09, 49-99)")]
    string CstPisEntradaId,

    [Range(0, 99.9999, ErrorMessage = "Alíquota PIS Saída deve estar entre 0% e 99,9999%")]
    decimal AliqPisSaida,

    [Range(0, 99.9999, ErrorMessage = "Alíquota PIS Entrada deve estar entre 0% e 99,9999%")]
    decimal AliqPisEntrada,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST COFINS Saída é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST COFINS Saída deve ser um código válido (01-09, 49-99)")]
    string CstCofinsSaidaId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "CST COFINS Entrada é obrigatório")]
    [RegularExpression(@"^(0[1-9]|49|[5-9]\d)$", ErrorMessage = "CST COFINS Entrada deve ser um código válido (01-09, 49-99)")]
    string CstCofinsEntradaId,

    [Range(0, 99.9999, ErrorMessage = "Alíquota COFINS Saída deve estar entre 0% e 99,9999%")]
    decimal AliqCofinsSaida,

    [Range(0, 99.9999, ErrorMessage = "Alíquota COFINS Entrada deve estar entre 0% e 99,9999%")]
    decimal AliqCofinsEntrada
);

public static partial class ModelMapper
{
    public static Result<ImpostoFederal, List<ValidationResult>> ToDomain(this ImpostoFederalDto self)
    {
        return ImpostoFederal.Create(
            self.ImpostoFederalId,
            self.Descricao,
            self.CstPisSaidaId,
            self.CstPisEntradaId,
            self.AliqPisSaida,
            self.AliqPisEntrada,
            self.CstCofinsSaidaId,
            self.CstCofinsEntradaId,
            self.AliqCofinsSaida,
            self.AliqCofinsEntrada);
    }

    public static ImpostoFederalDto ToDto(this ImpostoFederal self) => new(
        self.ImpostoFederalId,
        self.Descricao,
        self.CstPisSaidaId,
        self.CstPisEntradaId,
        self.AliqPisSaida,
        self.AliqPisEntrada,
        self.CstCofinsSaidaId,
        self.CstCofinsEntradaId,
        self.AliqCofinsSaida,
        self.AliqCofinsEntrada);
}
