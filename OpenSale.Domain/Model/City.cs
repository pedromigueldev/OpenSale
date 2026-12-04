using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record City(
    [property: Key]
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
) : BaseModel
{
    public string FullCode => $"{FederalUnityCode:D2}{CityCode:D7}";
    public string CityStateDisplay => $"{CityName}/{UnityName}";
}
