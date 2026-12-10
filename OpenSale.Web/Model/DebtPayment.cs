using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Web.Model;
public class DebtPayment : BaseModel
{
    [ForeignKey(nameof(Debt))]
    public Guid DebtId { get; set; }
    public virtual Debt? Debt { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? CreatedByUser { get; set; }
}