using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Interfaces;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class GroupDTO : BaseDTO, IMarketing
{
    public Guid SectionId { get; set; }
    public SectionDTO Section { get; set; } = null!;

    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    public string Description { get; set; } = null!; 
    public List<SubgroupDTO> Items { get; set; } = [];
}
