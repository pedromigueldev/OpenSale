using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record TabelaBPisCofins(
    [property: Key, Column(TypeName = "varchar(2)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [RegularExpression(@"^\d{2}$", ErrorMessage = "O campo 'Código' deve ter 2 dígitos.")]
    string TabelaBPisCofinsId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Descricao,

    [EnumDataType(typeof(TabelaBPisCofinsTipo))]
    TabelaBPisCofinsTipo Tipo
) : BaseModel;
