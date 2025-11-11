using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Model;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Group
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    public List<Subgroup>? Subgroups { get; set; }

    [ForeignKey("SectionId")]
    public int SectionId { get; set; }

    public static Group ToModel(GroupDTO dto)
    {
        return new Group
        {
            Id = dto.Id,
            Nome = dto.Nome,
            SectionId = dto.SectionId,
            Subgroups = dto.Subgroups?.ConvertAll(SubgroupDTO.ToModel)
        };
    }

    public static GroupDTO FromModel(Group model)
    {
        return new GroupDTO
        {
            Id = model.Id,
            Nome = model.Nome,
            SectionId = model.SectionId,
            Subgroups = model.Subgroups?.ConvertAll(SubgroupDTO.FromModel)
        };
    }
}