using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class StockLocation : BaseModel, IBaseModel<StockLocationDTO, StockLocation>
{
    public DateTime? FlowDate { get; set; }
    public string Description { get; set; } = string.Empty;
    
    [ForeignKey("Store")]
    public Guid? StoreId { get; set; }
    public virtual Store? Store
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                StoreId = value.Id;
        }
    }

    public static StockLocation DTOToModel(StockLocationDTO dto)
    {
        return new StockLocation
        {
            Description = dto.Description,
            StoreId = dto.StoreId,
            FlowDate = dto.FlowDate,
        };
    }

    public static StockLocationDTO ShallowModelToDTO(StockLocation? model)
    {
        if (model is null)
            return new();

        return new StockLocationDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            Description = model.Description,
            StoreId = model.StoreId,
            FlowDate = model.FlowDate,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt
        };
    }

    public static StockLocationDTO ModelToDTO(StockLocation model)
    {
        if (model is null)
            return new ();

        return new StockLocationDTO
        {
            Description = model.Description,
            StoreId = model.StoreId,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            Store = Store.ModelToDTO(model.Store),
            FlowDate = model.FlowDate,
            // stockFlowsDTO = [..model.StockFlows.Select(Model.StockFlows.ShallowModelToDTO)]
        };
    }

    public void SetFromDTO(StockLocationDTO dto)
    {
        Description = dto.Description ?? string.Empty;
        StoreId = dto.StoreId;
        FlowDate = dto.FlowDate;
    }
}