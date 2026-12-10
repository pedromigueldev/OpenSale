using OpenSale.Web.Model;

namespace OpenSale.Web.Components.Pages.Store.Data;

public class Store : PersonBaseModel, IBaseModel<StoreDTO, Store>
{
    public int CRT { get; set; }
    public static Store DTOToModel(StoreDTO dto)
    {
        
        var store = new Store
        {
            CRT = dto.CRT
        };

        store.SetBaseModelFromDTO(dto);
        return store;
    }

    public static StoreDTO ModelToDTO(Store? model)
    {
        if (model is null)
            return new ();

        var storeDTO = PersonBaseModel.ToDTO<StoreDTO, Store>(model);
        storeDTO.CRT = model.CRT;

        return storeDTO;
    }

    public void SetFromDTO(StoreDTO dto)
    {
        SetBaseModelFromDTO(dto);
        CRT = dto.CRT;
    }
}
