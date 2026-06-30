using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

public class CurrentAccountMovement : BaseModel
{
    [ForeignKey(nameof(CurrentAccount))]
    public Guid CurrentAccountId { get; set; }
    public virtual CurrentAccount? CurrentAccount { get; set; }
    public decimal Amount { get; set; }
    public FlowDirection MovementType { get; set; } = FlowDirection.Outflow;
    public FlowKind? PaymentReason { get; set; } = FlowKind.AccountsPayableSettlement;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? CreatedByUser { get; set; }
}