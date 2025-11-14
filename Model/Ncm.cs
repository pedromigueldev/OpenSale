using System;
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class NCM : BaseModel
{
    public int NCMId { get; set; }
    public int Exeption { get; set; }
    public int Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal FederalTaxRate { get; set; }
    public decimal StateTaxRate { get; set; }
    public decimal CityTaxRate { get; set; }
    public DateTime InitialTerm { get; set; }
    public DateTime EndTerm { get; set; }
    public string Serial { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
}
