using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model.SaleUpload;

public class TefTransactionUpload : BaseModel
{
    public int PosNumber { get; set; }
    public DateTime TefDate { get; set; }
    public int TefSequential { get; set; }
    public int? PaymentSequential { get; set; }
    public string TefOrderId { get; set; } = string.Empty;
    
    public TefModality? Modality { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    
    public TefTransactionType? TransactionType { get; set; }
    public int? Installments { get; set; }
    
    public TefStatus TefStatus { get; set; }
    
    public string CancellationReason { get; set; } = string.Empty;
    
    public string Nsu { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public string AcquirerCnpj { get; set; } = string.Empty;
    
    public Guid? SaleHeaderId { get; set; }
}