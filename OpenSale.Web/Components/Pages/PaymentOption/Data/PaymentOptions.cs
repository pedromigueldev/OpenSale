
using OpenSale.Web.Model;

public class PaymentOptions : BaseModel
{
    public required string Description {get; set;}
    public string DescriptionNF {get; set;} = string.Empty;
    public int Type {get; set;}
    public bool EnableChange {get; set;}
    public bool EnablePayment {get; set;}
    public bool EnableReceiving {get; set;}
    public bool EnableGenerateFinancials {get; set;}
    public bool EnableCheckLimit {get; set;}
}