using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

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

public class FiscalDataUploadDTO : BaseDTO, IValidatableObject
{
    [StringLength(20, ErrorMessage = "Número da nota deve ter no máximo 20 caracteres.")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [StringLength(5, ErrorMessage = "Série deve ter no máximo 5 caracteres.")]
    public string Series { get; set; } = string.Empty;

    [StringLength(44, ErrorMessage = "Chave de acesso deve ter 44 caracteres.")]
    public string AccessKey { get; set; } = string.Empty;

    public SefazStatus? SefazStatus { get; set; }

    [StringLength(50, ErrorMessage = "Protocolo deve ter no máximo 50 caracteres.")]
    public string Protocol { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Motivo de retorno deve ter no máximo 500 caracteres.")]
    public string ReturnReason { get; set; } = string.Empty;

    public string XmlContent { get; set; } = string.Empty;
    
    [StringLength(500, ErrorMessage = "Localização do XML deve ter no máximo 500 caracteres.")]
    public string XmlLocation { get; set; } = string.Empty;
    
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

        if (!string.IsNullOrEmpty(InvoiceNumber) && string.IsNullOrEmpty(Series))
        {
            yield return new ValidationResult(
                "Série é obrigatória quando o número da nota é informado.",
                [nameof(Series)]);
        }

        if (!string.IsNullOrEmpty(Series) && string.IsNullOrEmpty(InvoiceNumber))
        {
            yield return new ValidationResult(
                "Número da nota é obrigatório quando a série é informada.",
                [nameof(InvoiceNumber)]);
        }

        if (!string.IsNullOrEmpty(AccessKey))
        {
            if (string.IsNullOrEmpty(InvoiceNumber) || string.IsNullOrEmpty(Series))
            {
                yield return new ValidationResult(
                    "Número da nota e série são obrigatórios quando a chave de acesso é informada.",
                    [nameof(InvoiceNumber), nameof(Series)]);
            }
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