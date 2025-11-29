using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;
public class Store : PersonBaseModel
{
    public TaxType TaxType { get; set; }
    public bool IsSimplesNacional { get; set; }
    public bool IsTransportCompany { get; set; }
}
