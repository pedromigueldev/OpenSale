using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Cest(
    [property: Key]
    int CestId,

    [Range(1, 9999999, ErrorMessage = "O campo 'Código CEST' deve ser um número positivo entre 1 e 9999999.")]
    int Code,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    string Description,

    [MinLength(1, ErrorMessage = "Necessário ao menos 1 NCM.")]
    ICollection<int> NCMIds
) : BaseModel
{
    public string FormattedCode => Code.ToString().PadLeft(7, '0');
}
