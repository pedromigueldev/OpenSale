using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CityDto(
    StateId FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    string UnityName,

    CityId CityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome da cidade não pode exceder 200 caracteres.")]
    string CityName,
    StateDto State
);

public static partial class ModelMapper
{
    public static Result<City, List<ValidationResult>> ToDomain(this CityDto self)
    {
        var res = self.State.ToDomain();
        var stateId = StateId.Create(self.FederalUnityCode.Key);

        if (res is not State state) return res.UnwrapErr();
        if (stateId is not StateId federalUnityCode) return stateId.UnwrapErr();

        return City.Create(
            CityCode: self.CityCode,
            federalUnityCode,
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
