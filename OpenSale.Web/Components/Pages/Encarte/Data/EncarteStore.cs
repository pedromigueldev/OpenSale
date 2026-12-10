using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class EncarteStore : BaseModel, IBaseModel<EncarteStoreDTO, EncarteStore>
{
    public virtual required Store Store { get; set; }

    public static EncarteStore DTOToModel(EncarteStoreDTO dto)
    {
        return new EncarteStore
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Store = default!
        };
    }

    public static EncarteStoreDTO ModelToDTO(EncarteStore model)
    {
        return new EncarteStoreDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            StoreId = model.Store.Id,
            Store = model.Store != null ? Store.ModelToDTO(model.Store) : null
        };
    }

    public void SetFromDTO(EncarteStoreDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        Store = dto.Store != null ? Store.DTOToModel(dto.Store) : new Store { Id = dto.StoreId };
    }
}