using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

public class TaxClassification : BaseModel
{
    [ForeignKey("CST")]
    public Guid CSTId { get; set; }
    public virtual CST CST { get; set; } = null!;
    public string Description = string.Empty;
    public decimal TaxBaseReduction { get; set; }
    public decimal TaxRateReduction { get; set; }
    public int TaxIndicator { get; set; }
    public int EletronicFiscalDocument { get; set; }
}