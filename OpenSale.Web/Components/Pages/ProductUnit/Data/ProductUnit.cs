using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class ProductUnit : BaseModel, IBaseModel<ProductUnitDTO, ProductUnit>
{
    [Column(TypeName = "varchar(5)")]
    [StringLength(5)]
    public string DescriptionReduced { get; set; } = string.Empty;

    [Column(TypeName = "varchar(20)")]
    [StringLength(20)]
    public string Description { get; set; } = string.Empty;

    public static ProductUnit DTOToModel(ProductUnitDTO dto)
    {
        return new ProductUnit
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Description = dto.Description,
            DescriptionReduced = dto.DescriptionReduced
        };
    }

    public static ProductUnitDTO ModelToDTO(ProductUnit model)
    {
        return new ProductUnitDTO
        {

            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Description = model.Description,
            DescriptionReduced = model.DescriptionReduced
        };
    }

    public void SetFromDTO(ProductUnitDTO dto)
    {
        Description = dto.Description;
        DescriptionReduced = dto.DescriptionReduced;
    }
}