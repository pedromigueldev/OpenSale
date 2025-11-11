using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Subgroup
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    [ForeignKey("GroupId")]
    public int GroupId { get; set; }

    public static Subgroup ToModel(SubgroupDTO dto)
    {
        return new Subgroup
        {
            Id = dto.Id,
            Nome = dto.Nome,
            GroupId = dto.GroupId
        };
    }

    public static SubgroupDTO FromModel(Subgroup model)
    {
        return new SubgroupDTO
        {
            Id = model.Id,
            Nome = model.Nome,
            GroupId = model.GroupId
        };
    }
}