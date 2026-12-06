using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;


[SmartCtor(GenerateOptional = true)]
public partial record City(
    [property: Key]
    [property: DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Range(1, 9999999, ErrorMessage = "O código da cidade deve ser um número positivo.")]
    int CityCode,

    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    int FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    string UnityName,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome da cidade não pode exceder 200 caracteres.")]
    string CityName
) : BaseModel
{
    // CityCode already is the full 7-digit IBGE code (UF + municipality + check digit).
    public string FullCode => $"{CityCode:D7}";
    public string CityStateDisplay => $"{CityName}/{UnityName}";
}
