using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CityDto(
    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    int FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    string UnityName,

    [Range(1, 9999999, ErrorMessage = "O código da cidade deve ser um número positivo.")]
    int CityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome da cidade não pode exceder 200 caracteres.")]
    string CityName,
    StateDto State
)
{
    // CityCode already is the full 7-digit IBGE code (UF + municipality + check digit).
    public string FullCode => $"{CityCode:D7}";
    public string CityStateDisplay => $"{CityName}/{UnityName}";
};

public static partial class ModelMapper
{
    public static Result<City, List<ValidationResult>> ToDomain(this CityDto self)
    {
        var res = self.State.ToDomain();

        if (res is not State state) return res.UnwrapErr();

        return City.Create(
            CityCode: self.FederalUnityCode * 100000 + self.CityCode,
            self.FederalUnityCode,
            self.UnityName,
            self.CityName,
            state);
    }

    public static CityDto ToDto(this City self) => new(
        self.FederalUnityCode,
        self.UnityName,
        self.CityCode,
        self.CityName,
        self.State.ToDto());
}
