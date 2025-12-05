using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;
using OpenSale.Interfaces;

namespace OpenSale.Model;

public class Subgroup : BaseModel, IBaseModel<SubgroupDTO, Subgroup>, IMarketing
{
    public Guid GroupId { get; set; }
    public virtual Group Group { get; set; } = null!;
    public string Description { get; set; } = string.Empty;

    public void SetFromDTO(SubgroupDTO dto)
    {
        Id = dto.Id;
        GroupId = dto.GroupId;
        Description = dto.Description;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        Group = Group.DTOToModel(dto.Group);
    }

    public static Subgroup DTOToModel(SubgroupDTO dto)
    {
        return new Subgroup
        {
            Id = dto.Id,
            GroupId = dto.GroupId,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Group = Group.DTOToModel(dto.Group)
        };
    }

    public static SubgroupDTO ModelToDTO(Subgroup model)
    {
        return new SubgroupDTO
        {
            Id = model.Id,
            GroupId = model.GroupId,
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Group = Group.ModelToDTO(model.Group)
        };
    }
}