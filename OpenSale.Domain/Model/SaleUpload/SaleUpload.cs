namespace OpenSale.Domain.Model.SaleUpload;

public class SaleUpload : BaseModel
{
    public virtual required SaleHeaderUpload Header { get; set; }
    public virtual ICollection<SaleItemUpload> Items { get; set; } = [];
    public virtual SalePaymentUpload? Payment { get; set; }
    public virtual FiscalDataUpload? FiscalData { get; set; } = new();
    public virtual TefTransactionUpload? TefTransaction { get; set; }
}