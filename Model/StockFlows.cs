using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class StockFlows : BaseModel, IBaseModel<StockFlowsDTO, StockFlows>
{
    private Product? _product;

    [ForeignKey("Product")]
    public Guid ProductId { get; set; }

    [ForeignKey("StockLocation")]
    public Guid StockLocationId { get; set; }

    public DateTime FlowDate { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal Quantity { get; set; }

    public FlowKind FlowKind { get; set; }

    public string UserId { get; set; } = string.Empty;

    [StringLength(200)]
    public string Doc { get; set; } = string.Empty;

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

    public StockLocation? StockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                StockLocationId = value.Id;
        }
    }

    public static StockFlows DTOToModel(StockFlowsDTO dto)
    {
        return new StockFlows
        {
            ProductId = dto.ProductId,
            StockLocationId = dto.StockLocationId,
            FlowDate = dto.FlowDate ?? DateTime.Now,
            Quantity = dto.Quantity,
            FlowKind = dto.FlowKind,
            UserId = dto.UserId,
            Doc = dto.Doc ?? string.Empty
        };
    }

    public static StockFlowsDTO ModelToDTO(StockFlows model)
    {
        if (model is null)
            return new ();

        return new StockFlowsDTO
        {
            ProductId = model.ProductId,
            StockLocationId = model.StockLocationId,
            FlowDate = model.FlowDate,
            Quantity = model.Quantity,
            FlowKind = model.FlowKind,
            UserId = model.UserId,
            Doc = model.Doc,
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            Product = Product.ShallowModelToDTO(model.Product),
            StockLocation = StockLocation.ModelToDTO(model.StockLocation ?? new ())
        };
    }

    public void SetFromDTO(StockFlowsDTO dto)
    {
        ProductId = dto.ProductId;
        StockLocationId = dto.StockLocationId;
        FlowDate = dto.FlowDate ?? DateTime.Now;
        Quantity = dto.Quantity;
        FlowKind = dto.FlowKind;
        UserId = dto.UserId;
        Doc = dto.Doc ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }
}
