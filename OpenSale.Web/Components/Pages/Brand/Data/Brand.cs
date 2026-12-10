using System.ComponentModel;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Model;

public class Brand : BaseModel, IBaseModel<BrandDTO, Brand>
{
    public string Description { get; set; } = string.Empty;

    public static Brand DTOToModel(BrandDTO dto)
    {
        return new Brand ()
        {
            Description = dto.Description
        };
    }

    public static BrandDTO ModelToDTO(Brand model)
    {
        return new BrandDTO
        {
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
        };
    }

    public void SetFromDTO(BrandDTO dto)
    {
        Description = dto.Description ?? string.Empty;
    }
}