using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record IcmsOriginDto(
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [StringLength(1, ErrorMessage = "O campo 'Código' deve ter 1 caractere.")]
    string IcmsOriginId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<IcmsOrigin, List<ValidationResult>> ToDomain(this IcmsOriginDto self)
    {
        return IcmsOrigin.Create(
            self.IcmsOriginId,
            self.Description);
    }

    public static IcmsOriginDto ToDto(this IcmsOrigin self) => new(
        self.IcmsOriginId,
        self.Description);
}
