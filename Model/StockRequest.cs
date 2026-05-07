using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class StockRequest : BaseModel, IBaseModel<StockRequestDTO, StockRequest>
{
    public Status RequestStatus { get; set; } = Status.ACTIVE;
    public string UserId { get; set; } = string.Empty;
    [ForeignKey("OriginStockLocation")]
    public Guid? OriginStockLocationId { get; set; }

    [ForeignKey("DestinationStockLocation")]
    public Guid? DestinationStockLocationId { get; set; }
    public ICollection<StockRequestItem> Items { get; set; } = [];
    public virtual StockLocation? OriginStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value != null)
                OriginStockLocationId = value.Id;
        }
    }

    public virtual StockLocation? DestinationStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value != null)
                DestinationStockLocationId = value.Id;
        }
    }

    public static StockRequest DTOToModel(StockRequestDTO dto)
    {
        return new StockRequest
        {
            OriginStockLocationId = dto.OriginStockLocationId,
            DestinationStockLocationId = dto.DestinationStockLocationId,
            UserId = dto.UserId,
            RequestStatus = dto.RequestStatus
            // Items = dto.Items?.Select(StockRequestItem.DTOToModel).ToList() ?? []
        };
    }

    public static StockRequestDTO ModelToDTO(StockRequest model)
    {
        if (model is null)
            return new();

        return new StockRequestDTO
        {
            UserId = model.UserId,
            OriginStockLocation = StockLocation.ShallowModelToDTO(model.OriginStockLocation),
            DestinationStockLocation = StockLocation.ShallowModelToDTO(model.DestinationStockLocation),
            Items = model.Items?.Select(StockRequestItem.ModelToDTO).ToList() ?? [],
            OriginStockLocationId = model.OriginStockLocationId,
            DestinationStockLocationId = model.DestinationStockLocationId,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            RequestStatus = model.RequestStatus
        };
    }

    public void SetFromDTO(StockRequestDTO dto)
    {
        OriginStockLocationId = dto.OriginStockLocationId;
        DestinationStockLocationId = dto.DestinationStockLocationId;
        UpdatedAt = DateTime.UtcNow;
        RequestStatus = dto.RequestStatus;
    }
}