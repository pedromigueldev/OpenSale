using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record TableB(
    [property: Key, Column(TypeName = "varchar(2)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [StringLength(2, ErrorMessage = "O campo 'Código' deve ter no máximo 2 caracteres.")]
    string TableBId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description
) : BaseModel;
