using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public enum TaxType
{
    [Description("SIMPLES NACIONAL")]
    SIMPLES_NACIONAL,

    [Description("EXCESSO SUBLIMITE")]
    SIMPLES_NACIONAL_EXCESSO_SUBLIMITE,

    [Description("NORMAL")]
    NORMAL,
}

public class Supplier : PersonBaseModel, IBaseModel<SupplierDTO, Supplier>
{
    public TaxType TaxType { get;set;}
    public bool IsTransportCompany { get; set; }
    public static Supplier DTOToModel(SupplierDTO dto)
    {
        var supplier1 = ToModel<Supplier, SupplierDTO>(dto);
        supplier1.TaxType = dto.TaxType;
        supplier1.IsTransportCompany = dto.IsTransportCompany;
        return supplier1;
    }

    public static SupplierDTO ModelToDTO(Supplier model)
    {
        var supplier1 = ToDTO<SupplierDTO, Supplier>(model);
        supplier1.TaxType = model.TaxType;
        supplier1.IsTransportCompany = model.IsTransportCompany;
        return supplier1;
    }

    public void SetFromDTO(SupplierDTO dto)
    {
        SetBaseModelFromDTO(dto);
        TaxType = dto.TaxType;
        IsTransportCompany = dto.IsTransportCompany;
    }
}  