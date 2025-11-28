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
    public virtual Supplier Supplier {get;set;} = null!;
    public virtual Product Product {get;set;} = null!;
}