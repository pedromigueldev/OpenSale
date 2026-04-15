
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
            StoreId = dto.StoreId,
            Store = dto.Store is not null ? Store.DTOToModel(dto.Store) : new (),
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
            Description = model.Description,
            StoreId = model.StoreId,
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
        StoreId = dto.StoreId;
        Store = dto.Store is not null ? Store.DTOToModel(dto.Store) : new ();
        Items = [.. dto.Items.Select(EncarteItem.DTOToModel)];
    }
}