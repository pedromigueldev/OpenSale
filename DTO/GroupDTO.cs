using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class GroupDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo 'SectionId' é obrigatório.")]
    public int SectionId { get; set; }

    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    public required string Nome { get; set; }
    public List<SubgroupDTO>? Subgroups { get; set; }
}
