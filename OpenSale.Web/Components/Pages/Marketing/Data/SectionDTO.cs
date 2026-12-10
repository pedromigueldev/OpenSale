using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Interfaces;

namespace OpenSale.Web.DTO;

public class SectionDTO : BaseDTO, IMarketing
{
    public override bool Equals(object? obj) => 
        obj is SectionDTO other && Id == other.Id;
    public override int GetHashCode() => 
        Id.GetHashCode();
        
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Descrição' deve conter ao menos 3 caracteres.")]
    public string Description { get; set; } = null!;

    public List<GroupDTO> Groups { get; set; } = [];
}
