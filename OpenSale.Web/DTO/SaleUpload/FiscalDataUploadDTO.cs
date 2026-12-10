using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public enum SefazStatus
{
    [Description("Autorizado")]
    Authorized,
    [Description("Rejeitado")]
    Rejected,
    [Description("Denegado")]
    Denied,
    [Description("Cancelado")]
    Cancelled,
    [Description("Em processamento")]
    Processing,
    [Description("Pendente")]
    Pending
}

public class FiscalDataUploadDTO : IValidatableObject
{
    [StringLength(10, ErrorMessage = "Número da nota deve ter no máximo 10 caracteres.")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Range(0, 999, ErrorMessage = "Série deve ser no máximo 999")]
    public int Series { get; set; }

    [StringLength(44, ErrorMessage = "Chave de acesso deve ter 44 caracteres.")]
    public string? AccessKey { get; set; } = string.Empty;

    public SefazStatus? SefazStatus { get; set; }

    [StringLength(50, ErrorMessage = "Protocolo deve ter no máximo 50 caracteres.")]
    public string Protocol { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Motivo de retorno deve ter no máximo 500 caracteres.")]
    public string ReturnReason { get; set; } = string.Empty;

    public string XmlContent { get; set; } = string.Empty;
    
    [StringLength(64, ErrorMessage = "Hash do XML deve ter no máximo 64 caracteres.")]
    public string XmlHash { get; set; } = string.Empty;

    public DateTime? EmissionDateTime { get; set; }
    public DateTime? AuthorizationDateTime { get; set; }
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(50, ErrorMessage = "Protocolo de cancelamento deve ter no máximo 50 caracteres.")]
    public string CancellationProtocol { get; set; } = string.Empty;
    
    [StringLength(500, ErrorMessage = "Motivo de cancelamento deve ter no máximo 500 caracteres.")]
    public string CancellationReason { get; set; } = string.Empty;
    
    public string CancellationXml { get; set; } = string.Empty;

    private bool IsFiscalDataValid()
    {
        if (!string.IsNullOrEmpty(XmlContent) && string.IsNullOrEmpty(XmlHash))
            return false;

        if (SefazStatus == DTO.SefazStatus.Authorized && string.IsNullOrEmpty(Protocol))
            return false;

        if (SefazStatus == DTO.SefazStatus.Cancelled && string.IsNullOrEmpty(Protocol))
            return false;

        if (CancellationDateTime.HasValue)
        {
            if (string.IsNullOrEmpty(CancellationReason) || string.IsNullOrEmpty(CancellationProtocol))
                return false;
        }

        return true;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(AccessKey) && AccessKey.Length != 44)
        {
            yield return new ValidationResult(
                "Chave de acesso deve ter exatamente 44 caracteres.",
                [nameof(AccessKey)]);
        }

        if (!IsFiscalDataValid())
        {
            if (!string.IsNullOrEmpty(XmlContent) && string.IsNullOrEmpty(XmlHash))
            {
                yield return new ValidationResult(
                    "XML informado requer hash correspondente.",
                    [nameof(XmlHash)]);
            }

            if (SefazStatus == DTO.SefazStatus.Authorized && string.IsNullOrEmpty(Protocol))
            {
                yield return new ValidationResult(
                    "Documento autorizado requer protocolo.",
                    [nameof(Protocol)]);
            }

            if (SefazStatus == DTO.SefazStatus.Cancelled && string.IsNullOrEmpty(Protocol))
            {
                yield return new ValidationResult(
                    "Documento cancelado requer protocolo.",
                    [nameof(Protocol)]);
            }

            if (CancellationDateTime.HasValue)
            {
                if (string.IsNullOrEmpty(CancellationReason))
                {
                    yield return new ValidationResult(
                        "Documento cancelado requer motivo.",
                        [nameof(CancellationReason)]);
                }

                if (string.IsNullOrEmpty(CancellationProtocol))
                {
                    yield return new ValidationResult(
                        "Documento cancelado requer protocolo.",
                        [nameof(CancellationProtocol)]);
                }
            }
        }

        // Validar timeline
        if (EmissionDateTime.HasValue && AuthorizationDateTime.HasValue)
        {
            if (AuthorizationDateTime < EmissionDateTime)
            {
                yield return new ValidationResult(
                    "Data de autorização deve ser posterior à data de emissão.",
                    [nameof(AuthorizationDateTime)]);
            }
        }

        if (AuthorizationDateTime.HasValue && CancellationDateTime.HasValue)
        {
            if (CancellationDateTime < AuthorizationDateTime)
            {
                yield return new ValidationResult(
                    "Data de cancelamento deve ser posterior à data de autorização.",
                    [nameof(CancellationDateTime)]);
            }
        }

        if ((SefazStatus == DTO.SefazStatus.Authorized || SefazStatus == DTO.SefazStatus.Cancelled) && string.IsNullOrEmpty(Protocol))
        {
            yield return new ValidationResult(
                $"Protocolo é obrigatório quando o status é '{SefazStatus}'.",
                [nameof(Protocol)]);
        }

        if ((SefazStatus == DTO.SefazStatus.Rejected || SefazStatus == DTO.SefazStatus.Denied) && string.IsNullOrEmpty(ReturnReason))
        {
            yield return new ValidationResult(
                $"Motivo de retorno é obrigatório quando o status é '{SefazStatus}'.",
                [nameof(ReturnReason)]);
        }

        if (SefazStatus == DTO.SefazStatus.Authorized && !AuthorizationDateTime.HasValue)
        {
            yield return new ValidationResult(
                "Data de autorização é obrigatória quando o status é Autorizado.",
                [nameof(AuthorizationDateTime)]);
        }

        if (SefazStatus == DTO.SefazStatus.Cancelled && !CancellationDateTime.HasValue)
        {
            yield return new ValidationResult(
                "Data de cancelamento é obrigatória quando o status é Cancelado.",
                [nameof(CancellationDateTime)]);
        }
    }
}

public static class FiscalDataUploadMapper
{
    extension(Model.SaleUpload.FiscalDataUpload model)
    {
        public FiscalDataUploadDTO ShallowModelToDTO()
        {
            if (model is null)
                return new FiscalDataUploadDTO();

            return new FiscalDataUploadDTO
            {
                InvoiceNumber = model.InvoiceNumber,
                Series = model.Series,
                AccessKey = model.AccessKey,
                SefazStatus = model.SefazStatus,
                Protocol = model.Protocol,
                ReturnReason = model.ReturnReason,
                XmlContent = model.XmlContent,
                XmlHash = model.XmlHash,
                EmissionDateTime = model.EmissionDateTime,
                AuthorizationDateTime = model.AuthorizationDateTime,
                CancellationDateTime = model.CancellationDateTime,
                CancellationProtocol = model.CancellationProtocol,
                CancellationReason = model.CancellationReason,
                CancellationXml = model.CancellationXml
            };
        }

        public void SetFromDTO(FiscalDataUploadDTO? dto)
        {
            if (dto is null)
                return;

            model.InvoiceNumber = dto.InvoiceNumber;
            model.Series = dto.Series;
            model.AccessKey = dto.AccessKey;

            model.SefazStatus = dto.SefazStatus;
            model.Protocol = dto.Protocol;
            model.ReturnReason = dto.ReturnReason;

            model.XmlContent = dto.XmlContent;
            model.XmlHash = dto.XmlHash;

            model.EmissionDateTime = dto.EmissionDateTime;
            model.AuthorizationDateTime = dto.AuthorizationDateTime;
            model.CancellationDateTime = dto.CancellationDateTime;

            model.CancellationProtocol = dto.CancellationProtocol;
            model.CancellationReason = dto.CancellationReason;
            model.CancellationXml = dto.CancellationXml;
        }

        public FiscalDataUploadDTO ModelToDTO()
        {
            if (model is null)
                return new FiscalDataUploadDTO();

            return model.ShallowModelToDTO();
        }
    }

    extension(FiscalDataUploadDTO dto)
    {
        public Model.SaleUpload.FiscalDataUpload DTOToModel()
        {
            return new Model.SaleUpload.FiscalDataUpload
            {
                InvoiceNumber = dto.InvoiceNumber,
                Series = dto.Series,
                AccessKey = dto.AccessKey,
                SefazStatus = dto.SefazStatus,
                Protocol = dto.Protocol,
                ReturnReason = dto.ReturnReason,
                XmlContent = dto.XmlContent,
                XmlHash = dto.XmlHash,
                EmissionDateTime = dto.EmissionDateTime?.ToUniversalTime(),
                AuthorizationDateTime = dto.AuthorizationDateTime?.ToUniversalTime(),
                CancellationDateTime = dto.CancellationDateTime?.ToUniversalTime(),
                CancellationProtocol = dto.CancellationProtocol,
                CancellationReason = dto.CancellationReason,
                CancellationXml = dto.CancellationXml
            };
        }

        public Either<ValidationResult, Model.SaleUpload.FiscalDataUpload> ToDomain()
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