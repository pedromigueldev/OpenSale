using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StateDto(
    StateId StateCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome completo do estado é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome completo não pode exceder 100 caracteres.")]
    string Name,

    [Required(AllowEmptyStrings = false, ErrorMessage = "A sigla do estado é obrigatória.")]
    [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "A sigla deve conter exatamente 2 letras maiúsculas.")]
    string Abbreviation
);

public static partial class ModelMapper
{
    public static Result<State, List<ValidationResult>> ToDomain(this StateDto self) =>
        StateId.Create(self.StateCode.Key)
            .AndThen(id => State.Create(id, self.Name, self.Abbreviation));

    public static StateDto ToDto(this State self) => new(
        self.StateCode,
        self.Name,
        self.Abbreviation);
}
