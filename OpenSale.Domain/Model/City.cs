using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record CityId(
    [Range(1, 9999999, ErrorMessage = "O código da cidade deve ser um número positivo.")]
    int Key
)
{
    public override string ToString() => Key.ToString();
}

[SmartCtor(GenerateOptional = true)]
public partial record City(
    [property: Key]
    [property: DatabaseGenerated(DatabaseGeneratedOption.None)]
    CityId CityCode,

    [property: ForeignKey(nameof(State))]
    StateId FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    string UnityName,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome da cidade não pode exceder 200 caracteres.")]
    string CityName,

    State State
) : BaseModel;
