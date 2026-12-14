using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor(GenerateOptional = true)]
public partial record IcmsOrigin(
    [property: Key, Column("Code", TypeName = "varchar(1)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [StringLength(1, ErrorMessage = "O campo 'Código' deve ter 1 caractere.")]
    string IcmsOriginId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description
) : BaseModel;
