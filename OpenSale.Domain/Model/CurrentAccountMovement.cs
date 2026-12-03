using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Domain.Model;

public class CurrentAccountMovement : BaseModel
{
    [ForeignKey(nameof(CurrentAccount))]
    public Guid CurrentAccountId { get; set; }
    public virtual CurrentAccount? CurrentAccount { get; set; }
    public decimal Amount { get; set; }
    public AccountChartDirection MovementType { get; set; } = AccountChartDirection.Outflow;
    public AccountChartFlow? PaymentReason { get; set; } = AccountChartFlow.AccountsPayableSettlement;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? CreatedByUser { get; set; }
}