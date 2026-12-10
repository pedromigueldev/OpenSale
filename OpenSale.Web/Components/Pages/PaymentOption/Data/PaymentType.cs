namespace OpenSale.Web.Model;

public class PaymentType : BaseModel
{
    public int Code { get; set; }
    public string Description { get; set; } = string.Empty;
}