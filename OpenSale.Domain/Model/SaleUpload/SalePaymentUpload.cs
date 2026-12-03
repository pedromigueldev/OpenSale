using System.ComponentModel.DataAnnotations;
using OpenSale.Context;
using OpenSale.Domain.Model;

namespace OpenSale.Domain.Model.SaleUpload;

public class SalePaymentUpload : BaseModel
{
    public int PaymentSequential { get; set; }
    public int PaymentMethod { get; set; }
    public decimal AmountReceived { get; set; }
    public decimal Change { get; set; }
    public string Nsu { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public int? Installments { get; set; }
    
    public string TxId { get; set; } = string.Empty;
    public string E2EId { get; set; } = string.Empty;
    public string AcquirerCnpj { get; set; } = string.Empty;

    public int? TefTransactionId { get; set; }
}