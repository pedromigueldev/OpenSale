using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CfopDto(
    [Required(ErrorMessage = "Código CFOP é obrigatório.", AllowEmptyStrings = false)]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "Código deve ter exatamente 4 dígitos.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Código deve conter apenas 4 dígitos numéricos.")]
    [CfopIdValidation]
    string Id = "",

    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(300, ErrorMessage = "Descrição deve ter no máximo 300 caracteres.")]
    string Description = ""
)
{
    public CfopType Type => Cfop.GetCfopType(Id);
}

public static partial class ModelMapper
{
    public static Result<Cfop, List<ValidationResult>> ToDomain(this CfopDto self)
    {
        return Cfop.Create(
            self.Id,
            self.Description);
    }

    public static CfopDto ToDto(this Cfop self) => new(
        self.Id,
        self.Description);
}
