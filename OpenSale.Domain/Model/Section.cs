using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Section(
    [property: Key]
    int SectionId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Descrição' deve conter ao menos 3 caracteres.")]
    string Description,

    ICollection<Group> Groups
) : BaseModel;
