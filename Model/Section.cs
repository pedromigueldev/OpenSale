using System.ComponentModel.DataAnnotations;
using System.Text;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Model;

public class Section : BaseModel
{
    public string Description { get; set; } = string.Empty;
    public static Section ToModel(SectionDTO dto)
    {
        return new Section
        {
            Id = dto.Id,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt
        };
    }

    public static SectionDTO FromModel(Section model)
    {
        return new SectionDTO
        {
            Id = model.Id,
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt
        };
    }
}