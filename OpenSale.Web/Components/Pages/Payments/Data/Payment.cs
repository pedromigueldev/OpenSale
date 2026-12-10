using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using OpenSale.Web.Components.Pages.Client.Data;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class Payment : BaseModel
{
    [ForeignKey(nameof(Client))]
    public Guid ClientId { get; set; }
    [ForeignKey(nameof(Store))]
    public Guid StoreId { get; set; }
    public virtual Client? Client { get; set; }
    public virtual Store? Store { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal RemainingBalance { get; set; }
    public DebtSituation Situation { get; set; } = DebtSituation.ABERTO;
    public string DocumentNumber { get; set; } = "";
    public int CreatedBy { get; set; }
    public virtual string? CreatedByUser { get; set; }
    public string? Observation { get; set; }

    [ForeignKey(nameof(AccountChartRegister))]
    public Guid? AccountChartRegisterId { get; set; }
    public virtual AccountChartRegister? AccountChartRegister { get; set; }
    public string Description { get; set; } = string.Empty;

    public void SetFromDTO(DebtDTO dto)
    {
        ClientId = dto.SupplierId;
        IssueDate = dto.IssueDate;
        DueDate = dto.DueDate;
        Amount = dto.Amount;
        RemainingBalance = dto.RemainingBalance;
        Situation = dto.Situation;
        DocumentNumber = dto.Document;
        Observation = dto.Observation;
        Description = dto.Description;

        AccountChartRegisterId = dto.AccountChartRegisterId == Guid.Empty
            ? null
            : dto.AccountChartRegisterId;
    }
}

public class PaymentFilter
{
    public ClientDTO? Client { get; set; }
    public DateTime? DueDate { get; set; }
    public DebtSituationFilter Situation { get; set; } = DebtSituationFilter.ABERTO;
}
