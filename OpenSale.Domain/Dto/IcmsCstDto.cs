using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record IcmsCstDto(
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [StringLength(2, ErrorMessage = "O campo 'Código' deve ter no máximo 2 caracteres.")]
    string IcmsCstId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<IcmsCst, List<ValidationResult>> ToDomain(this IcmsCstDto self)
    {
        return IcmsCst.Create(
            self.IcmsCstId,
            self.Description);
    }

    public static IcmsCstDto ToDto(this IcmsCst self) => new(
        self.IcmsCstId,
        self.Description);
}
