using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

public class ProductSupplier : BaseModel
{
    [ForeignKey("Supplier")]
    public Guid SupplierId {get;set;}
    [ForeignKey("Product")]
    public Guid ProductId {get;set;}
    public string SupplierSaleUnit {get;set;} = string.Empty;
    public decimal Multiplier {get;set;}
    public Supplier Supplier {get;set;} = null!;
    public Product Product {get;set;} = null!;
}