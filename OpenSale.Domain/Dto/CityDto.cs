using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CityDto(
    int CityId,

    [Range(1, int.MaxValue, ErrorMessage = "O estado é obrigatório.")]
    int StateId,

    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    int FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    string UnityName,

    [Range(1, 9999999, ErrorMessage = "O código da cidade deve ser um número positivo.")]
    int CityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome da cidade não pode exceder 200 caracteres.")]
    string CityName
);

public static partial class ModelMapper
{
    public static Result<City, List<ValidationResult>> ToDomain(this CityDto self)
    {
        return City.Create(
            self.CityId,
            self.StateId,
            self.FederalUnityCode,
            self.UnityName,
            self.CityCode,
            self.CityName);
    }

    public static CityDto ToDto(this City self) => new(
        self.CityId,
        self.StateId,
        self.FederalUnityCode,
        self.UnityName,
        self.CityCode,
        self.CityName);
}
