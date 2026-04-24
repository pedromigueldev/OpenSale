using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class StockFlows : BaseModel, IBaseModel<StockFlowsDTO, StockFlows>
{
    private Product? _product;
    private StockLocation? _stock;

    public decimal Quantity { get; set; }
    public DateTime? FlowDate { get; set; }
    public FlowDirection Direction { get; set; }
    public string Observation { get; set; } = string.Empty;

    [ForeignKey("Product")]
    public Guid ProductId { get; set; }

    [ForeignKey("Stock")]
    public Guid StockId { get; set; }

    public virtual Product Product
    {
        get => _product!;
        set
        {
            _product = value;
            if (value is not null)
                ProductId = value.Id;
        }
    }

    public virtual StockLocation Stock
    {
        get => _stock!;
        set
        {
            _stock = value;
            if (value is not null)
                StockId = value.Id;
        }
    }

    public static StockFlows DTOToModel(StockFlowsDTO dto)
    {
        return new StockFlows
        {
            Quantity = dto.Quantity,
            Direction = dto.Direction,
            ProductId = dto.ProductId,
            StockId = dto.StockId,
            Observation = dto.Observation ?? string.Empty,
            FlowDate = dto.FlowDate
        };
    }

    public static StockFlowsDTO ModelToDTO(StockFlows model)
    {
        return new StockFlowsDTO
        {
            Quantity = model.Quantity,
            Direction = model.Direction,
            ProductId = model.ProductId,
            StockId = model.StockId,
            Observation = model.Observation,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            Product = Product.ShallowModelToDTO(model.Product),
            Stock = StockLocation.ModelToDTO(model.Stock),
            FlowDate = model.FlowDate
        };
    }

    public void SetFromDTO(StockFlowsDTO dto)
    {
        Quantity = dto.Quantity;
        Direction = dto.Direction;
        ProductId = dto.ProductId;
        StockId = dto.StockId;
        Observation = dto.Observation ?? string.Empty;
        FlowDate = dto.FlowDate;
    }
}
