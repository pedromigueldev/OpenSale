using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Group(
    [property: Key]
    int GroupId,

    int SectionId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    string Description,

    ICollection<Subgroup> Items
) : BaseModel;
