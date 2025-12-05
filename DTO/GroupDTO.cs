using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class GroupDTO : BaseDTO
{
    public Guid SectionId { get; set; }
    public SectionDTO Section { get; set; } = null!;

    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    public required string Description { get; set; }
    public SubgroupDTO[] Items { get; set; } = [];
}
