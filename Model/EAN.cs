using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

public class EAN : BaseModel
{
    public string EANString { get; set; } = string.Empty;
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
    public decimal Factor { get; set; }
    public bool IsTaxValid { get; set; }
}