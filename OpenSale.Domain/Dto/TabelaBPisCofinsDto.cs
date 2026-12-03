using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record TabelaBPisCofinsDto(
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [RegularExpression(@"^\d{2}$", ErrorMessage = "O campo 'Código' deve ter 2 dígitos.")]
    string TabelaBPisCofinsId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Descricao,

    [EnumDataType(typeof(TabelaBPisCofinsTipo))]
    TabelaBPisCofinsTipo Tipo
);

public static partial class ModelMapper
{
    public static Result<TabelaBPisCofins, List<ValidationResult>> ToDomain(this TabelaBPisCofinsDto self)
    {
        return TabelaBPisCofins.Create(
            self.TabelaBPisCofinsId,
            self.Descricao,
            self.Tipo);
    }

    public static TabelaBPisCofinsDto ToDto(this TabelaBPisCofins self) => new(
        self.TabelaBPisCofinsId,
        self.Descricao,
        self.Tipo);
}
