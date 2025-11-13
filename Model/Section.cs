using System.ComponentModel.DataAnnotations;
using System.Text;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Model;

public class Section
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    public List<Group>? Groups { get; set; }
    public static Section ToModel(SectionDTO dto)
    {
        return new Section
        {
            Id = dto.Id,
            Nome = dto.Nome,
            Groups = dto.Groups?.ConvertAll(Group.ToModel)
        };
    }

    public static SectionDTO FromModel(Section model)
    {
        return new SectionDTO
        {
            Id = model.Id,
            Nome = model.Nome,
            Groups = model.Groups?.ConvertAll(Group.FromModel)
        };
    }
}