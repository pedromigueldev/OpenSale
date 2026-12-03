using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model.SaleUpload;

public class FiscalDataUpload : BaseModel
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public int Series { get; set; }
    public string? AccessKey { get; set; } = string.Empty;
    public SefazStatus? SefazStatus { get; set; }
    public string Protocol { get; set; } = string.Empty;
    public string ReturnReason { get; set; } = string.Empty;

    public string XmlContent { get; set; } = string.Empty;
    public string XmlHash { get; set; } = string.Empty;

    public DateTime? EmissionDateTime { get; set; }
    public DateTime? AuthorizationDateTime { get; set; }
    public DateTime? CancellationDateTime { get; set; }

    public string CancellationProtocol { get; set; } = string.Empty;
    public string CancellationReason { get; set; } = string.Empty;
    public string CancellationXml { get; set; } = string.Empty;
}