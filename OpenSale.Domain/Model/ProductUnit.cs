using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record ProductUnit(
    [property: Key]
    int ProductUnitId,

    [property: Column(TypeName = "varchar(5)")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Sigla' é obrigatório.")]
    [StringLength(5, ErrorMessage = "O campo 'Sigla' deve ter no máximo 5 caracteres.")]
    string DescriptionReduced,

    [property: Column(TypeName = "varchar(20)")]
    [StringLength(20, ErrorMessage = "O campo 'Descrição' deve ter no máximo 20 caracteres.")]
    string Description
) : BaseModel;
