using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor(GenerateOptional = true)]
public partial record Cfop(
    [property: Key, Column("Codigo", TypeName = "char(4)")]
    [Required(ErrorMessage = "Código CFOP é obrigatório.", AllowEmptyStrings = false)]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "Código deve ter exatamente 4 dígitos.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Código deve conter apenas 4 dígitos numéricos.")]
    [CfopIdValidation]
    string Id = "",

    [property: Column(TypeName = "varchar(300)")]
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(300, ErrorMessage = "Descrição deve ter no máximo 300 caracteres.")]
    string Description = ""
) : BaseModel
{
    public CfopType Type => GetCfopType(Id);

    public static CfopType GetCfopType(string? id) => string.IsNullOrEmpty(id)
        ? CfopType.Unknown
        : id[0] switch
        {
            '1' or '2' or '3' => CfopType.Inbound,
            '5' or '6' or '7' => CfopType.Outbound,
            _ => CfopType.Unknown
        };
}
