using System.ComponentModel.DataAnnotations;
using System.Text;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;

namespace OpenSale.Model;

public class Section : BaseModel, IBaseModel<SectionDTO, Section>,  IMarketing
{
    public string Description { get; set; } = string.Empty;
    public List<Group> Groups { get; set; } = [];
    public void SetFromDTO(SectionDTO dto)
    {
        Id = dto.Id;
        Description = dto.Description;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        Groups = [.. dto.Groups.Select(Group.DTOToModel)];
    }

    public static Section DTOToModel(SectionDTO dto)
    {
        return new Section
        {
            Id = dto.Id,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Groups = [.. dto.Groups.Select(Group.DTOToModel)]
        };
    }

    public static SectionDTO ModelToDTO(Section model)
    {
        return new SectionDTO
        {
            Id = model.Id,
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Groups = [.. model.Groups.Select(Group.ModelToDTO)]
        };
    }
}