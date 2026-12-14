using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record PisCofinsCstDto(
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [RegularExpression(@"^\d{2}$", ErrorMessage = "O campo 'Código' deve ter 2 dígitos.")]
    string PisCofinsCstId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description,

    [EnumDataType(typeof(PisCofinsCstType))]
    PisCofinsCstType Type
);

public static partial class ModelMapper
{
    public static Result<PisCofinsCst, List<ValidationResult>> ToDomain(this PisCofinsCstDto self)
    {
        return PisCofinsCst.Create(
            self.PisCofinsCstId,
            self.Description,
            self.Type);
    }

    public static PisCofinsCstDto ToDto(this PisCofinsCst self) => new(
        self.PisCofinsCstId,
        self.Description,
        self.Type);
}
