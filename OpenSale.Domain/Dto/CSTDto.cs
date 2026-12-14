using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CSTDto(
    int CSTId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código CST' é obrigatório.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Código CST' deve ter 2 caracteres.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "O código CST deve conter apenas números.")]
    string CSTCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "A descrição deve ter entre 5 e 200 caracteres.")]
    string Description,

    string? IcmsOriginId,

    string? IcmsCstId
);

public static partial class ModelMapper
{
    public static Result<CST, List<ValidationResult>> ToDomain(this CSTDto self)
    {
        return CST.Create(
            self.CSTId,
            self.CSTCode,
            self.Description,
            self.IcmsOriginId,
            self.IcmsCstId);
    }

    public static CSTDto ToDto(this CST self) => new(
        self.CSTId,
        self.CSTCode,
        self.Description,
        self.IcmsOriginId,
        self.IcmsCstId);
}
