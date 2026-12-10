using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Context;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class SalePaymentUploadDTO : IValidatableObject
{
    [Required(ErrorMessage = "Sequencial do pagamento é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Sequencial do pagamento deve ser maior que zero.")]
    public int PaymentSequential { get; set; }

    [Required(ErrorMessage = "Forma de pagamento é obrigatória.")]
    public int PaymentMethod { get; set; }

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

    public PaymentType? FindPaymentType(ApiContext dbContext)
    {
        return dbContext.PaymentType
            .FirstOrDefault(p => p.Code == PaymentMethod);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();

        var paymentType = FindPaymentType(dbContext);
        if (paymentType is null)
        {
            yield return new ValidationResult(
                $"Forma de pagamento '{PaymentMethod}' não encontrada.",
                [nameof(PaymentMethod)]);
            yield break;
        }

        var description = paymentType.Description;
        var isPix = description.Contains("PIX", StringComparison.OrdinalIgnoreCase);
        var isCard = description.Contains("Cartão", StringComparison.OrdinalIgnoreCase);
        var isCreditCard = description.Contains("Cartão Crédito", StringComparison.OrdinalIgnoreCase);

        if (AmountReceived <= 0)
        {
            yield return new ValidationResult(
                "Valor recebido deve ser maior que zero.",
                [nameof(AmountReceived)]);
        }

        if (Change < 0)
        {
            yield return new ValidationResult(
                "Troco deve ser maior ou igual a zero.",
                [nameof(Change)]);
        }

        if (Change > AmountReceived)
        {
            yield return new ValidationResult(
                "Troco não pode ser maior que o valor recebido.",
                [nameof(Change)]);
        }

        if (isPix && Change > 0)
        {
            yield return new ValidationResult(
                "PIX não permite troco.",
                [nameof(Change)]);
        }

        if (isCard)
        {
            var missing = new List<string>();

            if (string.IsNullOrWhiteSpace(Nsu))
                missing.Add(nameof(Nsu));

            if (string.IsNullOrWhiteSpace(AuthorizationCode))
                missing.Add(nameof(AuthorizationCode));

            if (string.IsNullOrWhiteSpace(CardBrand))
                missing.Add(nameof(CardBrand));

            if (string.IsNullOrWhiteSpace(AcquirerCnpj))
                missing.Add(nameof(AcquirerCnpj));

            if (missing.Count > 0)
            {
                yield return new ValidationResult(
                    $"Campos obrigatórios para pagamento com cartão: {string.Join(", ", missing)}",
                    missing);
            }

            var cnpj = new string([.. AcquirerCnpj.Where(char.IsLetterOrDigit)]);

            if (cnpj.Length != 14)
            {
                yield return new ValidationResult(
                    "CNPJ da credenciadora deve conter 14 caracteres alfanuméricos.",
                    [nameof(AcquirerCnpj)]);
            }
        }

        if (isCreditCard)
        {
            if (!Installments.HasValue || Installments.Value < 1 || Installments.Value > 24)
            {
                yield return new ValidationResult(
                    "Cartão de crédito deve possuir entre 1 e 24 parcelas.",
                    [nameof(Installments)]);
            }
        }

        if (isPix)
        {
            var missing = new List<string>();

            if (string.IsNullOrWhiteSpace(TxId))
                missing.Add(nameof(TxId));

            if (string.IsNullOrWhiteSpace(E2EId))
                missing.Add(nameof(E2EId));

            if (missing.Count > 0)
            {
                yield return new ValidationResult(
                    $"Campos obrigatórios para PIX: {string.Join(", ", missing)}",
                    missing);
            }
        }
    }
}

public static class SalePaymentUploadMapper
{
    extension(Model.SaleUpload.SalePaymentUpload model)
    {
        public SalePaymentUploadDTO ShallowModelToDTO()
        {
            if (model is null)
                return new SalePaymentUploadDTO();

            return new SalePaymentUploadDTO
            {
                PaymentSequential = model.PaymentSequential,
                PaymentMethod = model.PaymentMethod,
                AmountReceived = model.AmountReceived,
                Change = model.Change,

                Nsu = model.Nsu,
                AuthorizationCode = model.AuthorizationCode,
                CardBrand = model.CardBrand,
                Installments = model.Installments,

                TxId = model.TxId,
                E2EId = model.E2EId,
                AcquirerCnpj = model.AcquirerCnpj,
                TefTransactionId = model.TefTransactionId
            };
        }

        public void SetFromDTO(SalePaymentUploadDTO? dto)
        {
            if (dto is null)
                return;

            model.PaymentSequential = dto.PaymentSequential;
            model.PaymentMethod = dto.PaymentMethod;
            model.AmountReceived = dto.AmountReceived;
            model.Change = dto.Change;

            model.Nsu = dto.Nsu;
            model.AuthorizationCode = dto.AuthorizationCode;
            model.CardBrand = dto.CardBrand;
            model.Installments = dto.Installments;

            model.TxId = dto.TxId;
            model.E2EId = dto.E2EId;
            model.AcquirerCnpj = dto.AcquirerCnpj;
            model.TefTransactionId = dto.TefTransactionId;
        }

        public SalePaymentUploadDTO ModelToDTO()
        {
            if (model is null)
                return new SalePaymentUploadDTO();

            return model.ShallowModelToDTO();
        }
    }

    extension(SalePaymentUploadDTO dto)
    {
        public Model.SaleUpload.SalePaymentUpload DTOToModel()
        {
            return new Model.SaleUpload.SalePaymentUpload
            {
                PaymentSequential = dto.PaymentSequential,
                PaymentMethod = dto.PaymentMethod,
                AmountReceived = dto.AmountReceived,
                Change = dto.Change,

                Nsu = dto.Nsu,
                AuthorizationCode = dto.AuthorizationCode,
                CardBrand = dto.CardBrand,
                Installments = dto.Installments,

                TxId = dto.TxId,
                E2EId = dto.E2EId,
                AcquirerCnpj = dto.AcquirerCnpj,
                TefTransactionId = dto.TefTransactionId
            };
        }

        public Either<ValidationResult, Model.SaleUpload.SalePaymentUpload> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);

            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var firstError = validationResults.First();

                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "",
                    [firstError.ErrorMessage ?? ""]
                );
            }

            return dto.DTOToModel();
        }
    }
}