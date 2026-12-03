using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class StockFlows : BaseModel, IBaseModel<StockFlowsDTO, StockFlows>
{
    public Guid? StockProductId { get; set; }
    public Guid? StockLocationId { get; set; }
    [ForeignKey(nameof(StockProductId) + "," + nameof(StockLocationId))]
    public virtual Stock? Stock { get; set; }
    public DateTime FlowDate { get; set; }
    [Column(TypeName = "decimal(18,4)")]
    public decimal Quantity { get; set; }
    public FlowKind FlowKind { get; set; }
    public string UserId { get; set; } = string.Empty;
    [StringLength(200)]
    public string Doc { get; set; } = string.Empty;
    public static StockFlows DTOToModel(StockFlowsDTO dto)
    {
        return new StockFlows
        {
            StockProductId = dto.StockProductId,
            StockLocationId = dto.StockLocationId,
            FlowDate = dto.FlowDate ?? DateTime.Now,
            Quantity = dto.Quantity,
            FlowKind = dto.FlowKind,
            UserId = dto.UserId,
            Doc = dto.Doc ?? string.Empty
        };
    }

    public static StockFlowsDTO ShallowModelToDTO(StockFlows? model)
    {
        if (model is null)
            return new();

        return new StockFlowsDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            StockDTO = model.StockProductId.HasValue && model.StockLocationId.HasValue
                ? new StockDTO { ProductId = model.StockProductId.Value, StockLocationId = model.StockLocationId.Value }
                : null,
            FlowDate = model.FlowDate,
            Quantity = model.Quantity,
            FlowKind = model.FlowKind,
            UserId = model.UserId,
            Doc = model.Doc,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
        };
    }

    public static StockFlowsDTO ModelToDTO(StockFlows model)
    {
        if (model is null)
            return new ();

        var someStock = model.Stock ?? new Stock { ProductId = model.StockProductId ?? Guid.Empty, StockLocationId = model.StockLocationId ?? Guid.Empty };

        var newSF = new StockFlowsDTO
        {
            FlowDate = model.FlowDate,
            Quantity = model.Quantity,
            FlowKind = model.FlowKind,
            UserId = model.UserId,
            Doc = model.Doc,
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            StockDTO = Stock.ModelToDTO(someStock)
        };

        return newSF;
    }

    public void SetFromDTO(StockFlowsDTO dto)
    {
        StockProductId = dto.StockDTO?.ProductId;
        StockLocationId = dto.StockDTO?.StockLocationId;
        FlowDate = dto.FlowDate ?? DateTime.Now;
        Quantity = dto.Quantity;
        FlowKind = dto.FlowKind;
        UserId = dto.UserId;
        Doc = dto.Doc ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }
}
