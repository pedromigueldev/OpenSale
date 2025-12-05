using OpenSale.DTO;
using OpenSale.Interfaces;

namespace OpenSale.Model;

public class Group : BaseModel, IBaseModel<GroupDTO, Group>, IMarketing
{
    public Guid SectionId { get; set; }
    public virtual Section Section { get; set; } = null!;
    public virtual List<Subgroup> Items { get; set; } = [];
    public string Description { get; set; } = string.Empty;

    public void SetFromDTO(GroupDTO dto)
    {
        Id = dto.Id;
        SectionId = dto.SectionId;
        Description = dto.Description;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        Items = [.. dto.Items.Select(dto => Subgroup.DTOToModel(dto))];
    }
    public static Group DTOToModel(GroupDTO dto)
    {
        return new Group
        {
            Id = dto.Id,
            SectionId = dto.SectionId,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Items = [.. dto.Items.Select(itemDto => Subgroup.DTOToModel(itemDto))]
        };
    }

    public static GroupDTO ModelToDTO(Group model)
    {
        return new GroupDTO
        {
            Id = model.Id,
            SectionId = model.SectionId,
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Items = [.. model.Items.Select(item => Subgroup.ModelToDTO(item))]
        };
    }
}