using Microsoft.EntityFrameworkCore;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class Similar : BaseModel, IBaseModel<SimilarDTO, Similar>
{
    public string Description { get; set; } = string.Empty;
    public virtual List<Product> Products { get; set; } = [];

    public static Similar DTOToModel(SimilarDTO dto)
    {
        return new Similar
        {
            Description = dto.Description,
            Products = dto.Products?.Select(p => Product.DTOToModel(p)).ToList() ?? []
        };
    }

    public static SimilarDTO ModelToDTO(Similar model)
    {
        return new SimilarDTO
        {
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            Products = model.Products?.Select(p => Product.ShallowModelToDTO(p)).ToList() ?? [],
            ProductCount = model.Products?.Count ?? 0
        };
    }

    public void SetFromDTO(SimilarDTO dto)
    {
        Description = dto.Description ?? string.Empty;
        Products = dto.Products?.Select(p => Product.DTOToModel(p)).ToList() ?? [];
    }
}