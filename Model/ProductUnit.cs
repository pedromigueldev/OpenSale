using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class ProductUnit : BaseModel, IBaseModel<ProductUnitDTO, ProductUnit>
{
    [Column(TypeName = "varchar(5)")]
    [StringLength(5)]
    public string Description { get; set; } = String.Empty;

    public static ProductUnit DTOToModel(ProductUnitDTO dto)
    {
        return new ProductUnit
        {
            Id = dto.Id,
            Description = dto.Description
        };
    }

    public static ProductUnitDTO ModelToDTO(ProductUnit model)
    {
        return new ProductUnitDTO
        {
            Id = model.Id,
            Description = model.Description
        };
    }

    public void SetFromDTO(ProductUnitDTO dto)
    {
        Description = dto.Description;
    }
}