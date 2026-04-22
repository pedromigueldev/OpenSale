
using OpenSale.DTO;

namespace OpenSale.Model;
public class Encarte : BaseModel, IBaseModel<EncarteDTO, Encarte>
{
    public DateTime StartDate { get; set; } = DateTime.Now;
    public required DateTime EndDate { get; set; }
    public string? Description { get; set; }
    public Guid? StoreId { get; set; }
    public ICollection<Store> Store { get; set; } = [];
    public ICollection<EncarteItem> Items { get; set; } = [];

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
            Store = dto.Store.Select(Model.Store.DTOToModel).ToList(),
            Items = dto.Items.Select(EncarteItem.DTOToModel).ToList()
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
            Store = [.. model.Store.Select(Model.Store.ModelToDTO)],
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
        Store = [.. dto.Store.Select(Model.Store.DTOToModel)];
        Items = [.. dto.Items.Select(EncarteItem.DTOToModel)];
    }
}