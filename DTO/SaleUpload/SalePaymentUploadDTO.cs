using System.ComponentModel.DataAnnotations;
using OpenSale.Context;
using OpenSale.Model;

namespace OpenSale.DTO;

public class SalePaymentUploadDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Sequencial do pagamento é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Sequencial do pagamento deve ser maior que zero.")]
    public int PaymentSequential { get; set; }

    [Required(ErrorMessage = "Forma de pagamento é obrigatória.")]
    [StringLength(30, ErrorMessage = "Forma de pagamento deve ter no máximo 30 caracteres.")]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required(ErrorMessage = "Valor recebido é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Valor recebido deve ser maior que zero.")]
    public decimal AmountReceived { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Troco deve ser maior ou igual a zero.")]
    public decimal Change { get; set; }

    public string Nsu { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    
    [Range(0, 24, ErrorMessage = "Parcelas deve ser entre 0 e 24.")]
    public int? Installments { get; set; }
    
    public string TxId { get; set; } = string.Empty;
    public string E2EId { get; set; } = string.Empty;
    public string AcquirerCnpj { get; set; } = string.Empty;

    public int? TefTransactionId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();

        // Validar se a forma de pagamento existe no PaymentOptions
        if (dbContext is not null && !string.IsNullOrEmpty(PaymentMethod))
        {
            var paymentOption = dbContext.PaymentOptions
                .FirstOrDefault(p => p.Description == PaymentMethod || p.DescriptionNF == PaymentMethod);

            if (paymentOption == null)
            {
                yield return new ValidationResult(
                    $"Forma de pagamento '{PaymentMethod}' não encontrada no sistema. Verifique o cadastro de PaymentOptions.",
                    [nameof(PaymentMethod)]);
            }
            else
            {
                if (!paymentOption.EnablePayment)
                {
                    yield return new ValidationResult(
                        $"A forma de pagamento '{PaymentMethod}' não está habilitada para pagamentos.",
                        [nameof(PaymentMethod)]);
                }

                if (Change > 0 && !paymentOption.EnableChange)
                {
                    yield return new ValidationResult(
                        $"A forma de pagamento '{PaymentMethod}' não permite troco.",
                        [nameof(Change)]);
                }

                if (!paymentOption.EnableReceiving)
                {
                    yield return new ValidationResult(
                        $"A forma de pagamento '{PaymentMethod}' não está habilitada para recebimento.",
                        [nameof(PaymentMethod)]);
                }
            }
        }

        // Validar transações eletrônicas
        var isElectronic = PaymentMethod != "Dinheiro" && 
                          PaymentMethod != "Cheque" && 
                          !PaymentMethod.Contains("Crédito Interno");

        if (isElectronic)
        {
            var errorFields = new List<string>();

            if (string.IsNullOrEmpty(Nsu))
                errorFields.Add(nameof(Nsu));
            
            if (string.IsNullOrEmpty(AuthorizationCode))
                errorFields.Add(nameof(AuthorizationCode));

            if (PaymentMethod.Contains("Cartão") && string.IsNullOrEmpty(CardBrand))
                errorFields.Add(nameof(CardBrand));

            if (PaymentMethod == "PIX" && string.IsNullOrEmpty(TxId))
                errorFields.Add(nameof(TxId));

            if (PaymentMethod.Contains("Cartão") && string.IsNullOrEmpty(AcquirerCnpj))
                errorFields.Add(nameof(AcquirerCnpj));

            if (PaymentMethod == "Cartão Crédito" && Installments.HasValue && Installments.Value > 1)
                if (Installments.Value < 2 || Installments.Value > 24)
                    errorFields.Add(nameof(Installments));

            if (errorFields.Count != 0)
            {
                yield return new ValidationResult(
                    $"Dados da transação eletrônica incompletos. Campos obrigatórios: {string.Join(", ", errorFields)}",
                    errorFields);
            }
        }

        if (Change > AmountReceived)
        {
            yield return new ValidationResult(
                "Troco não pode ser maior que o valor recebido.",
                [nameof(Change)]);
        }

        if (AmountReceived <= 0)
        {
            yield return new ValidationResult(
                "Valor recebido deve ser maior que zero.",
                [nameof(AmountReceived)]);
        }

        if (PaymentMethod == "Cartão Crédito" && Installments.HasValue)
            if (Installments.Value < 1)
                yield return new ValidationResult(
                    "Cartão de crédito deve ter pelo menos 1 parcela.",
                    [nameof(Installments)]);

        if (PaymentMethod == "PIX" && Change > 0)
            yield return new ValidationResult(
                "PIX não permite troco.",
                [nameof(Change)]);

        if (!string.IsNullOrEmpty(AcquirerCnpj))
        {
            var cnpj = AcquirerCnpj.Replace(".", "").Replace("-", "").Replace("/", "");
            if (cnpj.Length != 14)
            {
                yield return new ValidationResult(
                    "CNPJ da credenciadora deve ter 14 dígitos.",
                    [nameof(AcquirerCnpj)]);
            }
        }

        if (PaymentMethod == "PIX" && !string.IsNullOrEmpty(E2EId))
        {
            yield return new ValidationResult(
                "E2EId deve existir quando houver PIX.",
                [nameof(E2EId)]);
        }
    }
}