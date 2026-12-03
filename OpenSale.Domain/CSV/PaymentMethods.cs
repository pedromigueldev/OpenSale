namespace OpenSale.Domain.Model.CSV;

public class PaymentMethodExcel
{
    public int Code { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Observation { get; set; } = string.Empty;
}