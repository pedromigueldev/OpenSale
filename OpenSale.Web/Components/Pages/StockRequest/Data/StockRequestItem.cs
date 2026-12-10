using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class StockRequestItem : BaseModel
{
    // [ForeignKey("StockRequest")]
    // public required Guid StockRequestId { get; set; }
    public Guid ProductId { get; set; }
    public virtual Product? Product { get; set; }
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