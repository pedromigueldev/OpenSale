namespace OpenSale.Model.SaleUpload;

public class SaleUpload : BaseModel
{
    public required SaleHeaderUpload Header { get; set; }
    public ICollection<SaleItemUpload> Items { get; set; } = [];
    public SalePaymentUpload? Payment { get; set; }
    public FiscalDataUpload? FiscalData { get; set; } = new();
    public TefTransactionUpload? TefTransaction { get; set; }
}