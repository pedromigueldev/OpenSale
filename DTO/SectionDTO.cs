using System.ComponentModel.DataAnnotations;
using OpenSale.Interfaces;

namespace OpenSale.DTO;

public class SectionDTO : BaseDTO, IMarketing
{
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Descrição' deve conter ao menos 3 caracteres.")]
    public string Description { get; set; } = null!;

    public List<GroupDTO> Groups { get; set; } = [];
}
