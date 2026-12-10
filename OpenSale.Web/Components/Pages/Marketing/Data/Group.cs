using OpenSale.Web.DTO;
using OpenSale.Web.Interfaces;

namespace OpenSale.Web.Model;

public class Group : BaseModel, IBaseModel<GroupDTO, Group>, IMarketing
{
    public Guid SectionId { get; set; }
    public virtual Section Section { get; set; } = null!;
    public virtual List<Subgroup> Items { get; set; } = [];
    public string Description { get; set; } = string.Empty;

    public void SetFromDTO(GroupDTO dto)
    {
        Id = dto.Id != Guid.Empty ? dto.Id : Id;
        SectionId = dto.SectionId != Guid.Empty ? dto.SectionId : SectionId;
        Description = dto.Description;
        Items = [.. dto.Items.Select(Subgroup.DTOToModel)];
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