namespace OpenSale.Model;

public enum PersonType
{
    NaturalPerson,
    LegalPerson

}
public class Client : PersonBaseModel
{
    public string ContactName { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
}