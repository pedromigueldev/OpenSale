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

public class Supplier : PersonBaseModel
{
    public TaxType TaxType { get;set;}
    public bool IsTransportCompany { get; set; }
    public void FromDTO (SupplierDTO supplier)
    {
        SetBaseModelFromDTO(supplier);
        TaxType = supplier.TaxType;
        IsTransportCompany = supplier.IsTransportCompany;
    }

    public static SupplierDTO ToDTO (Supplier supplier)
    {
        var supplier1 = ToDTO<SupplierDTO, Supplier>(supplier);
        supplier1.TaxType = supplier.TaxType;
        supplier1.IsTransportCompany = supplier.IsTransportCompany;
        return supplier1;
    }

    public static Supplier ToModel (SupplierDTO dto)
    {
        var supplier1 = ToModel<Supplier, SupplierDTO>(dto);
        supplier1.TaxType = dto.TaxType;
        supplier1.IsTransportCompany = dto.IsTransportCompany;
        return supplier1;
    }
}  