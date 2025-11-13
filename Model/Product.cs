using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace OpenSale.Model;

public class Product : BaseModel
{
    public int ShortId { get; set; }
    public string Description { get; set; } = String.Empty;
    public string DescriptionReduced { get; set; } = String.Empty;

    [ForeignKey("Brand")]
    public Guid BrandId { get; set; }
    [ForeignKey("Section")] 
    public Guid SectionId { get; set; }
    [ForeignKey("Group")]
    public Guid GroupId { get; set; }
    [ForeignKey("Subgroup")]
    public Guid SubgroupId { get; set; }

    public string SaleUnit { get; set; } = String.Empty;
    public string PurchaseUnit { get; set; } = String.Empty;
    public decimal SaleQuantity { get; set; }
    public decimal PurchaseQuantity { get; set; }
    public bool HasStock { get; set; }
    public bool IsFractioned { get; set; }
    public bool HasScaleIntegration { get; set; }
    public bool HasPDVIntegration { get; set; }
    public decimal MaxDiscount { get; set; }

    [ForeignKey("CST")]
    public Guid CSTId { get; set; }
    [ForeignKey("TaxClassification")]
    public Guid TaxClassificationId { get; set; }
    [ForeignKey("NCM")]
    public Guid NCMId { get; set; }
    [ForeignKey("Cest")]
    public Guid CestId { get; set; }

    public DateTime InactivationDate { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public byte[] Image { get; set; } = [];


    //Lazy load ---------------------------------
    public Brand Brand { get; set; } = null!;
    public Section Section { get; set; } = null!;
    public Group Group { get; set; } = null!;
    public Subgroup Subgroup { get; set; } = null!;
    public CST CST { get; set; } = null!;
    public TaxClassification TaxClassification { get; set; } = null!;
    public NCM NCM { get; set; } = null!;
    public Cest Cest { get; set; } = null!;
}