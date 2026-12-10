using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model.SaleUpload;
public class SaleHeaderUpload : BaseModel
{
    public int StoreId { get; set; }
    public int PosNumber { get; set; }
    public DateTime SaleDate { get; set; }
    public int SequentialNumber { get; set; }
    public SaleOperationType OperationType { get; set; }
    public string FiscalDocumentType { get; set; } = string.Empty;
    public SaleHeaderStatus SaleStatus { get; set; }
    public decimal GrossTotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal AdditionTotal { get; set; }
    public decimal NetTotal { get; set; }
    public int? ClientId { get; set; }
    public string CpfOnInvoice { get; set; } = string.Empty;
    public string OrderOrigin { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public string Observation { get; set; } = string.Empty;
    public DateTime OpeningDateTime { get; set; }
    public DateTime? ClosingDateTime { get; set; }
}