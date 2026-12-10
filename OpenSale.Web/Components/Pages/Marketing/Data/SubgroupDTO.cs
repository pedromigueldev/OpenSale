using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Interfaces;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class SubgroupDTO : BaseDTO, IMarketing
{
    public Guid GroupId { get; set; }
    public virtual GroupDTO Group { get; set; } = null!;

    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    public string Description { get; set; } = null!;
}
