using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public enum PersonType
{
    NaturalPerson,
    LegalPerson

}
public class Client : BaseModel
{
    public int ShortId { get; set; }
    public PersonType PersonType { get; set; }
    public string Document { get; set; } = string.Empty;
    public string IERG { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string StreetName { get; set; } = string.Empty;
    public int Number { get; set; }
    public string Neighborhood { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string IbgeId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Whatsapp { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
}