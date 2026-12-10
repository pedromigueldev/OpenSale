using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public enum TefStatus
{
    [Description("Aberto")]
    Open,
    [Description("Em processamento")]
    Processing,
    [Description("Autorizado")]
    Authorized,
    [Description("Falha")]
    Failed,
    [Description("Negado")]
    Denied,
    [Description("Cancelado")]
    Cancelled,
    [Description("Estornado")]
    Reversed,
    [Description("Arquivado")]
    Archived,
    [Description("Cancelamento solicitado")]
    CancellationRequested
}

public enum TefModality
{
    [Description("mobTEF")]
    MobTEF
}

public enum TefTransactionType
{
    [Description("Venda")]
    Sale,
    [Description("Cancelamento")]
    Cancellation,
    [Description("Estorno")]
    Reversal
}

public class TefTransactionUploadDTO : IValidatableObject
{
    [Required(ErrorMessage = "PDV number is required")]
    public int PosNumber { get; set; }
    
    [Required(ErrorMessage = "TEF date is required")]
    public DateTime TefDate { get; set; }
    
    [Required(ErrorMessage = "TEF sequential is required")]
    [Range(1, int.MaxValue, ErrorMessage = "TEF sequential must be greater than 0")]
    public int TefSequential { get; set; }
    
    public int? PaymentSequential { get; set; }
    public string TefOrderId { get; set; } = string.Empty;
    
    public TefModality? Modality { get; set; }
    
    [Required(ErrorMessage = "Payment method is required")]
    public string PaymentMethod { get; set; } = string.Empty;
    
    public TefTransactionType? TransactionType { get; set; }
    public int? Installments { get; set; }
    
    [Required(ErrorMessage = "TEF status is required")]
    public TefStatus Status { get; set; }
    
    public string CancellationReason { get; set; } = string.Empty;
    
    public string Nsu { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public string AcquirerCnpj { get; set; } = string.Empty;
    
    public Guid? SaleHeaderId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Modality.HasValue && !Enum.IsDefined(Modality.Value))
        {
            yield return new ValidationResult(
                $"Modalidade inválida. Valores permitidos: {string.Join(", ", Enum.GetNames<TefModality>())}",
                [nameof(Modality)]);
        }

        if (TransactionType.HasValue && !Enum.IsDefined(TransactionType.Value))
        {
            yield return new ValidationResult(
                $"Tipo de transação inválido. Valores permitidos: {string.Join(", ", Enum.GetNames<TefTransactionType>())}",
                [nameof(TransactionType)]);
        }

        if (Status == TefStatus.Authorized)
        {
            if (string.IsNullOrEmpty(Nsu))
            {
                yield return new ValidationResult(
                    "Transação autorizada requer NSU.",
                    [nameof(Nsu)]);
            }

            if (string.IsNullOrEmpty(AuthorizationCode))
            {
                yield return new ValidationResult(
                    "Transação autorizada requer código de autorização.",
                    [nameof(AuthorizationCode)]);
            }

            if (PaymentMethod.Contains("Cartão") && string.IsNullOrEmpty(CardBrand))
            {
                yield return new ValidationResult(
                    "Transação com cartão autorizada requer bandeira.",
                    [nameof(CardBrand)]);
            }
        }

        if (Status == TefStatus.Cancelled && string.IsNullOrEmpty(CancellationReason))
        {
            yield return new ValidationResult(
                "Transação cancelada requer motivo.",
                [nameof(CancellationReason)]);
        }

        if (Installments.HasValue && Installments.Value > 1 && PaymentMethod != "Cartão Crédito")
        {
            yield return new ValidationResult(
                "Parcelamento só é permitido para cartão de crédito.",
                [nameof(Installments)]);
        }

        if (Status == TefStatus.Cancelled && string.IsNullOrEmpty(CancellationReason))
        {
            yield return new ValidationResult(
                "Motivo de cancelamento é obrigatório quando status é Cancelado.",
                [nameof(CancellationReason)]);
        }

        if (Status == TefStatus.Authorized || Status == TefStatus.Processing)
        {
            if (string.IsNullOrEmpty(Nsu) || string.IsNullOrEmpty(AuthorizationCode))
            {
                yield return new ValidationResult(
                    "Transações em processamento ou autorizadas requerem NSU e código de autorização.",
                    [nameof(Nsu), nameof(AuthorizationCode)]);
            }
        }
    }
}

public static class TefTransactionUploadMapper
{
    extension(Model.SaleUpload.TefTransactionUpload model)
    {
        public TefTransactionUploadDTO ShallowModelToDTO()
        {
            if (model is null)
                return new TefTransactionUploadDTO();

            return new TefTransactionUploadDTO
            {
                PosNumber = model.PosNumber,
                TefDate = model.TefDate,
                TefSequential = model.TefSequential,
                PaymentSequential = model.PaymentSequential,
                TefOrderId = model.TefOrderId,

                Modality = model.Modality,
                PaymentMethod = model.PaymentMethod,
                TransactionType = model.TransactionType,
                Installments = model.Installments,

                Status = model.TefStatus,
                CancellationReason = model.CancellationReason,

                Nsu = model.Nsu,
                AuthorizationCode = model.AuthorizationCode,
                CardBrand = model.CardBrand,
                AcquirerCnpj = model.AcquirerCnpj,

                SaleHeaderId = model.SaleHeaderId
            };
        }

        public void SetFromDTO(TefTransactionUploadDTO? dto)
        {
            if (dto is null)
                return;

            model.PosNumber = dto.PosNumber;
            model.TefDate = dto.TefDate;
            model.TefSequential = dto.TefSequential;
            model.PaymentSequential = dto.PaymentSequential;
            model.TefOrderId = dto.TefOrderId;

            model.Modality = dto.Modality;
            model.PaymentMethod = dto.PaymentMethod;
            model.TransactionType = dto.TransactionType;
            model.Installments = dto.Installments;

            model.TefStatus = dto.Status;
            model.CancellationReason = dto.CancellationReason;

            model.Nsu = dto.Nsu;
            model.AuthorizationCode = dto.AuthorizationCode;
            model.CardBrand = dto.CardBrand;
            model.AcquirerCnpj = dto.AcquirerCnpj;

            model.SaleHeaderId = dto.SaleHeaderId;
        }

        public TefTransactionUploadDTO ModelToDTO()
        {
            if (model is null)
                return new TefTransactionUploadDTO();

            return model.ShallowModelToDTO();
        }
    }

    extension(TefTransactionUploadDTO dto)
    {
        public Model.SaleUpload.TefTransactionUpload DTOToModel()
        {
            return new Model.SaleUpload.TefTransactionUpload
            {
                PosNumber = dto.PosNumber,
                TefDate = dto.TefDate,
                TefSequential = dto.TefSequential,
                PaymentSequential = dto.PaymentSequential,
                TefOrderId = dto.TefOrderId,

                Modality = dto.Modality,
                PaymentMethod = dto.PaymentMethod,
                TransactionType = dto.TransactionType,
                Installments = dto.Installments,

                TefStatus = dto.Status,
                CancellationReason = dto.CancellationReason,

                Nsu = dto.Nsu,
                AuthorizationCode = dto.AuthorizationCode,
                CardBrand = dto.CardBrand,
                AcquirerCnpj = dto.AcquirerCnpj,

                SaleHeaderId = dto.SaleHeaderId
            };
        }

        public Either<ValidationResult, Model.SaleUpload.TefTransactionUpload> ToDomain()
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