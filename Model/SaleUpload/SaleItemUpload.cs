using System.ComponentModel.DataAnnotations;

namespace OpenSale.Model.SaleUpload;

public class SaleItemUpload : BaseModel
{
    public int ItemSequential { get; set; }
    public int? ProductId { get; set; }
    public string Ean { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal Addition { get; set; }
    public decimal TotalItem { get; set; }
    public bool IsCancelled { get; set; }
    public string Ncm { get; set; } = string.Empty;
    public string Cest { get; set; } = string.Empty;
    public string Cfop { get; set; } = string.Empty;
    public string Cst { get; set; } = string.Empty;
    public string Csosn { get; set; } = string.Empty;
    public string TaxClassification { get; set; } = string.Empty;
    public string PisAliquot { get; set; } = string.Empty;
    public string CofinsAliquot { get; set; } = string.Empty;
    public decimal IcmsAliquot { get; set; }
}