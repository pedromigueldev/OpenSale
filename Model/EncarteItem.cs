
using OpenSale.DTO;

namespace OpenSale.Model;

public class EncarteItem : BaseModel, IBaseModel<EncarteItemDTO, EncarteItem>
{
    public required Product Product { get; set; }
    public decimal Price { get; set; }

    public static EncarteItem DTOToModel(EncarteItemDTO dto)
    {
        return new EncarteItem
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Price = dto.Price,
            Product = dto.Product != null ? Product.DTOToModel(dto.Product) : new Product { Id = dto.ProductId }
        };
    }

    public static EncarteItemDTO ModelToDTO(EncarteItem model)
    {
        return new EncarteItemDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Price = model.Price,
            ProductId = model.Product.Id,
            Product = model.Product != null ? Product.ModelToDTO(model.Product) : null
        };
    }

    public void SetFromDTO(EncarteItemDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        Price = dto.Price;
        Product = dto.Product != null ? Product.DTOToModel(dto.Product) : new Product { Id = dto.ProductId };
    }
}