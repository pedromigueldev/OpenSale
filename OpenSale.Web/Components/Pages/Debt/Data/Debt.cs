using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Components.Pages.Supplier.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;
public enum DebtSituation
{
    ABERTO,
    LIQUIDADO,
    CANCELADO,
    PARCIALMENTE_LIQUIDADO
}

public enum DebtSituationFilter
{
    ABERTO,
    PARCIALMENTE_LIQUIDADO
}

public class Debt : BaseModel
{
    [ForeignKey(nameof(Supplier))]
    public Guid SupplierId { get; set; }
    [ForeignKey(nameof(Store))]
    public Guid StoreId { get; set; }
    public virtual Supplier? Supplier { get; set; }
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
        SupplierId = dto.SupplierId;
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

public class DebtFilter
{
    public SupplierDTO? Supplier { get; set; }
    public DateTime? DueDate { get; set; }
    public DebtSituationFilter Situation { get; set; } = DebtSituationFilter.ABERTO;
}

public static class DebtFilterMapper
{
    extension (DebtSituationFilter debtFilter)
    {
        public DebtSituation ToDebitSituation ()
        {
            return debtFilter switch
            {
                DebtSituationFilter.ABERTO => DebtSituation.ABERTO,
                DebtSituationFilter.PARCIALMENTE_LIQUIDADO => DebtSituation.PARCIALMENTE_LIQUIDADO,
                _ => throw new NotImplementedException()
            };
        }
    }
}