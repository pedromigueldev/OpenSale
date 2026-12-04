using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StateDto(
    int StateId,

    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    int FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome completo do estado é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome completo não pode exceder 100 caracteres.")]
    string UnityName,

    [Required(AllowEmptyStrings = false, ErrorMessage = "A sigla do estado é obrigatória.")]
    [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "A sigla deve conter exatamente 2 letras maiúsculas.")]
    string UnityShortName
);

public static partial class ModelMapper
{
    public static Result<State, List<ValidationResult>> ToDomain(this StateDto self)
    {
        return State.Create(
            self.StateId,
            self.FederalUnityCode,
            self.UnityName,
            self.UnityShortName);
    }

    public static StateDto ToDto(this State self) => new(
        self.StateId,
        self.FederalUnityCode,
        self.UnityName,
        self.UnityShortName);
}
