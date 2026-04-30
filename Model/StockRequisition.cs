using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class StockRequisition : BaseModel, IBaseModel<StockRequisitionDTO, StockRequisition>
{
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }

    [ForeignKey("OriginStockLocation")]
    public Guid OriginStockLocationId { get; set; }

    [ForeignKey("DestinationStockLocation")]
    public Guid DestinationStockLocationId { get; set; }

    public DateTime RequisitionDate { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal Quantity { get; set; }

    public string UserId { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Observation { get; set; }
    public virtual Product? Product
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ProductId = value.Id;
        }
    }

    public virtual StockLocation? OriginStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                OriginStockLocationId = value.Id;
        }
    }

    public virtual StockLocation? DestinationStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                DestinationStockLocationId = value.Id;
        }
    }

    public static StockRequisition DTOToModel(StockRequisitionDTO dto)
    {
        return new StockRequisition
        {
            ProductId = dto.ProductId,
            OriginStockLocationId = dto.OriginStockLocationId,
            DestinationStockLocationId = dto.DestinationStockLocationId,
            RequisitionDate = dto.RequisitionDate ?? DateTime.UtcNow,
            Quantity = dto.Quantity,
            UserId = dto.UserId,
            Observation = dto.Observation
        };
    }

    public static StockRequisitionDTO ModelToDTO(StockRequisition model)
    {
        if (model is null)
            return new();

        return new StockRequisitionDTO
        {
            ProductId = model.ProductId,
            OriginStockLocationId = model.OriginStockLocationId,
            DestinationStockLocationId = model.DestinationStockLocationId,
            RequisitionDate = model.RequisitionDate,
            Quantity = model.Quantity,
            UserId = model.UserId,
            Observation = model.Observation,
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Product = Product.ShallowModelToDTO(model.Product),
            OriginStockLocation = StockLocation.ModelToDTO(model.OriginStockLocation ?? new()),
            DestinationStockLocation = StockLocation.ModelToDTO(model.DestinationStockLocation ?? new())
        };
    }

    public void SetFromDTO(StockRequisitionDTO dto)
    {
        ProductId = dto.ProductId;
        OriginStockLocationId = dto.OriginStockLocationId;
        DestinationStockLocationId = dto.DestinationStockLocationId;
        RequisitionDate = dto.RequisitionDate ?? DateTime.UtcNow;
        Quantity = dto.Quantity;
        UserId = dto.UserId;
        Observation = dto.Observation;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public StockFlows GenerateOriginFlow()
    {
        return new StockFlows
        {
            // ProductId = ProductId,
            // StockLocationId = OriginStockLocationId,
            FlowDate = DateTime.UtcNow,
            Quantity = -Quantity,
            FlowKind = FlowKind.Request,
            UserId = UserId,
            Doc = $"REQ-{ShortId}",
        };
    }
    
    public StockFlows GenerateDestinationFlow()
    {
        return new StockFlows
        {
            // ProductId = ProductId,
            // StockLocationId = DestinationStockLocationId,
            FlowDate = DateTime.UtcNow,
            Quantity = Quantity,
            FlowKind = FlowKind.Request,
            UserId = UserId,
            Doc = $"REQ-{ShortId}",
        };
    }
}
