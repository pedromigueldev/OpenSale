using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;
public class Store : PersonBaseModel
{
    public int CRT { get; set; }

    public void FromDTO (StoreDTO supplier)
    {
        SetBaseModelFromDTO(supplier);
        CRT = supplier.CRT;
    }

    public static StoreDTO ToDTO (Store model)
    {
        var entity = ToDTO<StoreDTO, Store>(model);
        entity.CRT = model.CRT;
        return entity;
    }

    public static Store ToModel (StoreDTO dto)
    {
        var entity = ToModel<Store, StoreDTO>(dto);
        entity.CRT = dto.CRT;
        return entity;
    }
}
