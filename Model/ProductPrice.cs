using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

public class ProductPrice : BaseModel
{
    [ForeignKey("Store")]
    public Guid StoreId { get; set; }
    public virtual Store Store { get; set; } = null!;
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
    public decimal Cost { get; set; }
    public decimal Markup { get; set; }
    public decimal OfferPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal Markup2 { get; set; }
    public decimal OfferPrice2 { get; set; }
    public decimal SalePrice2 { get; set; }
    public decimal MinQuantitySale2 { get; set; }
    public decimal Markup3 { get; set; }
    public decimal OfferPrice3 { get; set; }
    public decimal SalePrice3 { get; set; }
    public decimal MinQuantitySale3 { get; set; }

}