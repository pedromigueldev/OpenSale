using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record StateId(
    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    int Key
)
{
    public override string ToString() => Key.ToString();
}

[SmartCtor(GenerateOptional = true)]
public partial record State(
    [property: Key]
    [property: DatabaseGenerated(DatabaseGeneratedOption.None)]
    StateId FederalUnityCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O nome completo do estado é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome completo não pode exceder 100 caracteres.")]
    string UnityName,

    [Required(AllowEmptyStrings = false, ErrorMessage = "A sigla do estado é obrigatória.")]
    [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "A sigla deve conter exatamente 2 letras maiúsculas.")]
    string UnityShortName
) : BaseModel;
