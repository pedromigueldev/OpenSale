using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Stock : BaseModel, IBaseModel<StockDTO, Stock>
{
    private Store? _store;

    public DateTime? DateFlow { get; set; }
    public string Description { get; set; } = string.Empty;

    [ForeignKey("Store")]
    public Guid? StoreId { get; set; }

    public virtual Store Store
    {
        get => _store!;
        set
        {
            _store = value;
            if (value is not null)
                StoreId = value.Id;
        }
    }

    public static Stock DTOToModel(StockDTO dto)
    {
        return new Stock
        {
            Description = dto.Description,
            StoreId = dto.StoreId,
            DateFlow = dto.DateFlow
        };
    }

    public static StockDTO ModelToDTO(Stock model)
    {
        if (model is null)
            return new ();
        
        return new StockDTO
        {
            Description = model.Description,
            StoreId = model.StoreId,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            Store = Store.ModelToDTO(model.Store),
            DateFlow = model.DateFlow
        };
    }

    public void SetFromDTO(StockDTO dto)
    {
        Description = dto.Description ?? string.Empty;
        StoreId = dto.StoreId;
        DateFlow = dto.DateFlow;
    }
}