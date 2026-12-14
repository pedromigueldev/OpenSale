using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CityDto(
    StateId StateCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    string StateName,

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
        var stateId = StateId.Create(self.StateCode.Key);

        if (res is not State state) return res.UnwrapErr();
        if (stateId is not StateId stateCode) return stateId.UnwrapErr();

        return City.Create(
            CityCode: self.CityCode,
            stateCode,
            self.StateName,
            self.CityName,
            state);
    }

    public static CityDto ToDto(this City self) => new(
        self.StateCode,
        self.StateName,
        self.CityCode,
        self.CityName,
        self.State.ToDto());
}
