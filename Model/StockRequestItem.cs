using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class StockRequestItem : BaseModel
{
    // [ForeignKey("StockRequest")]
    // public required Guid StockRequestId { get; set; }
    public Guid ProductId { get; set; }
    public Product? Product
    {
        get => field;
        set
        {
            field = value;
            if (value != null)
                ProductId = value.Id;
        }
    }
    public decimal Quantity { get; set; }
    public static StockRequestItem DTOToModel(StockRequestItemDTO dto)
    {
        return new StockRequestItem
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity

        };
    }
    public static StockRequestItemDTO ModelToDTO(StockRequestItem model)
    {
        if (model is null)
            return new();

        return new StockRequestItemDTO
        {
            ProductId = model.ProductId,
            Product = Product.ShallowModelToDTO(model.Product),
            Quantity = model.Quantity
        };
    }
    public void SetFromDTO(StockRequestItemDTO dto)
    {
        ProductId = dto.ProductId;
        Quantity = dto.Quantity;
    }
}