
using OpenSale.DTO;

namespace OpenSale.Model;
public class Encarte : BaseModel, IBaseModel<EncarteDTO, Encarte>
{
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public required DateTime EndDate { get; set; }
    public string? Description { get; set; }
    public Status EncarteStatus { get; set; } = Status.PENDING;
    public virtual ICollection<EncarteStore> EncarteStores { get; set; } = [];
    public virtual ICollection<EncarteItem> Items { get; set; } = [];

    public static Encarte DTOToModel(EncarteDTO dto)
    {
        return new Encarte
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            StartDate = dto.StartDate.ToUniversalTime(),
            EndDate = dto.EndDate.ToUniversalTime(),
            Description = dto.Description,
            EncarteStatus = dto.EncarteStatus,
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
            EncarteStatus = model.EncarteStatus,
            EncarteStores = [.. model.EncarteStores.Select(EncarteStore.ModelToDTO)],
            Items = [.. model.Items.Select(EncarteItem.ModelToDTO)],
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
        EncarteStatus = dto.EncarteStatus;
    }
}