using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record FiscalDataUploadDto(
    int FiscalDataUploadId,

    [StringLength(10, ErrorMessage = "Número da nota deve ter no máximo 10 caracteres.")]
    string InvoiceNumber,

    [Range(0, 999, ErrorMessage = "Série deve ser no máximo 999")]
    int Series,

    [RegularExpression(@"^.{44}$", ErrorMessage = "Chave de acesso deve ter 44 caracteres.")]
    string? AccessKey,

    [EnumDataType(typeof(SefazStatus), ErrorMessage = "Status SEFAZ inválido.")]
    SefazStatus? SefazStatus,

    [StringLength(50, ErrorMessage = "Protocolo deve ter no máximo 50 caracteres.")]
    [RequiredWhenType(nameof(SefazStatus), Common.SefazStatus.Authorized, ErrorMessage = "Nota autorizada precisa do protocolo.")]
    [RequiredWhenType(nameof(SefazStatus), Common.SefazStatus.Cancelled, ErrorMessage = "Nota cancelada precisa do protocolo.")]
    string Protocol,

    [StringLength(500, ErrorMessage = "Motivo de retorno deve ter no máximo 500 caracteres.")]
    [RequiredWhenType(nameof(SefazStatus), Common.SefazStatus.Rejected, ErrorMessage = "Nota rejeitada precisa do motivo de retorno.")]
    [RequiredWhenType(nameof(SefazStatus), Common.SefazStatus.Denied, ErrorMessage = "Nota denegada precisa do motivo de retorno.")]
    string ReturnReason,

    string XmlContent,

    [StringLength(64, ErrorMessage = "Hash do XML deve ter no máximo 64 caracteres.")]
    string XmlHash,

    DateTime? EmissionDateTime,

    [RequiredWhenType(nameof(SefazStatus), Common.SefazStatus.Authorized, ErrorMessage = "Nota autorizada precisa da data de autorização.")]
    [GreaterThanOrEqualTo(nameof(EmissionDateTime), ErrorMessage = "Data de autorização não pode ser anterior à emissão.")]
    DateTime? AuthorizationDateTime,

    [RequiredWhenType(nameof(SefazStatus), Common.SefazStatus.Cancelled, ErrorMessage = "Nota cancelada precisa da data de cancelamento.")]
    [GreaterThanOrEqualTo(nameof(AuthorizationDateTime), ErrorMessage = "Data de cancelamento não pode ser anterior à autorização.")]
    DateTime? CancellationDateTime,

    [StringLength(50, ErrorMessage = "Protocolo de cancelamento deve ter no máximo 50 caracteres.")]
    string CancellationProtocol,

    [StringLength(500, ErrorMessage = "Motivo de cancelamento deve ter no máximo 500 caracteres.")]
    string CancellationReason,

    string CancellationXml
);

public static partial class ModelMapper
{
    public static Result<FiscalDataUpload, List<ValidationResult>> ToDomain(this FiscalDataUploadDto self)
    {
        return FiscalDataUpload.Create(
            self.FiscalDataUploadId,
            self.InvoiceNumber,
            self.Series,
            self.AccessKey,
            self.SefazStatus,
            self.Protocol,
            self.ReturnReason,
            self.XmlContent,
            self.XmlHash,
            self.EmissionDateTime,
            self.AuthorizationDateTime,
            self.CancellationDateTime,
            self.CancellationProtocol,
            self.CancellationReason,
            self.CancellationXml);
    }

    public static FiscalDataUploadDto ToDto(this FiscalDataUpload self) => new(
        self.FiscalDataUploadId,
        self.InvoiceNumber,
        self.Series,
        self.AccessKey,
        self.SefazStatus,
        self.Protocol,
        self.ReturnReason,
        self.XmlContent,
        self.XmlHash,
        self.EmissionDateTime,
        self.AuthorizationDateTime,
        self.CancellationDateTime,
        self.CancellationProtocol,
        self.CancellationReason,
        self.CancellationXml);
}
