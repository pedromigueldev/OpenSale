using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Store : PersonBaseModel, IBaseModel<StoreDTO, Store>
{
    public int CRT { get; set; }
    public static Store DTOToModel(StoreDTO dto)
    {
        return new Store
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,

            Name = dto.Name,
            Document = dto.Document,
            Email = dto.Email,
            Phone = dto.Phone,

            CRT = dto.CRT
        };
    }

    public static StoreDTO ModelToDTO(Store model)
    {
        return new StoreDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,

            Name = model.Name,
            Document = model.Document,
            Email = model.Email,
            Phone = model.Phone,

            CRT = model.CRT
        };
    }

    public void SetFromDTO(StoreDTO dto)
    {
        Name = dto.Name;
        Document = dto.Document;
        Email = dto.Email;
        Phone = dto.Phone;
        CRT = dto.CRT;
    }
}
