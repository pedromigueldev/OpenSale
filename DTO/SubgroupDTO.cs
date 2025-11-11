using System.ComponentModel.DataAnnotations;
using OpenSale.Model;
using OpenSale.Model;

namespace OpenSale.DTO;

public class SubgroupDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo 'SectionId' é obrigatório.")]
    public int SectionId { get; set; }

    [Required(ErrorMessage = "O campo 'GroupId' é obrigatório.")]
    public int GroupId { get; set; }

    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    public required string Nome { get; set; }
}
