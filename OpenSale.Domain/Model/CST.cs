using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record CST(
    [property: Key]
    int CSTId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código CST' é obrigatório.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Código CST' deve ter 2 caracteres.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "O código CST deve conter apenas números.")]
    string CSTCode,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "A descrição deve ter entre 5 e 200 caracteres.")]
    string Description,

    string? IcmsOriginId,

    string? IcmsCstId
) : BaseModel
{
    public string Code => $"{IcmsOriginId}{IcmsCstId}";
}
