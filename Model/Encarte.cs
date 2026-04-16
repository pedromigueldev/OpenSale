
using OpenSale.DTO;

namespace OpenSale.Model;
public class Encarte : BaseModel, IBaseModel<EncarteDTO, Encarte>
{
    public DateTime StartDate { get; set; } = DateTime.Now;
    public required DateTime EndDate { get; set; }
    public string? Description { get; set; }
    public Guid? StoreId { get; set; }
    public Store? Store { get; set; }
    public List<EncarteItem> Items { get; set; } = [];

    public static Encarte DTOToModel(EncarteDTO dto)
    {
        return new Encarte
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Description = dto.Description,
            StoreId = dto.StoreId.IfNone(Guid.Empty),
            Store = dto.Store.Map(Store.DTOToModel).IfNone(new Store ()),
            Items = [.. dto.Items.Select(EncarteItem.DTOToModel)]
        };
    }

    public static EncarteDTO ModelToDTO(Encarte model)
    {
        return new EncarteDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Description = model.Description ?? "",
            StoreId = Optional(model.StoreId),
            Store = Store.ModelToDTO(model.Store),
            Items = [.. model.Items.Select(EncarteItem.ModelToDTO)]
        };
    }

    public void SetFromDTO(EncarteDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        StartDate = dto.StartDate;
        EndDate = dto.EndDate;
        Description = dto.Description;
        StoreId = dto.StoreId.IfNone(Guid.Empty);
        Store = dto.Store.Map(Store.DTOToModel).IfNone(new Store ());
        Items = [.. dto.Items.Select(EncarteItem.DTOToModel)];
    }
}