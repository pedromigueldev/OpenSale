using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public class SectionDTO : BaseDTO
{
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Descrição' deve conter ao menos 3 caracteres.")]
    public required string Description { get; set; }

    public GroupDTO[] Groups { get; set; } = [];
}
