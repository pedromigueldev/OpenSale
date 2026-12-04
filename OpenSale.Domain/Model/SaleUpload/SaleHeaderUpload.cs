using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record SaleHeaderUpload(
    [property: Key]
    int SaleHeaderUploadId,

    [Range(1, int.MaxValue, ErrorMessage = "ID da loja é obrigatório.")]
    int StoreId,

    int PosNumber,

    DateTime SaleDate,

    int SequentialNumber,

    [EnumDataType(typeof(SaleOperationType), ErrorMessage = "Tipo de operação inválido.")]
    SaleOperationType OperationType,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Tipo de documento fiscal é obrigatório.")]
    [StringLength(20, ErrorMessage = "Tipo de documento fiscal deve ter no máximo 20 caracteres.")]
    string FiscalDocumentType,

    [EnumDataType(typeof(SaleHeaderStatus), ErrorMessage = "Situação da venda inválida.")]
    SaleHeaderStatus SaleStatus,

    [Range(0, double.MaxValue, ErrorMessage = "Total bruto deve ser maior ou igual a zero.")]
    decimal GrossTotal,

    [Range(0, double.MaxValue, ErrorMessage = "Total de descontos deve ser maior ou igual a zero.")]
    decimal DiscountTotal,

    [Range(0, double.MaxValue, ErrorMessage = "Total de acréscimos deve ser maior ou igual a zero.")]
    decimal AdditionTotal,

    [Range(0, double.MaxValue, ErrorMessage = "Total líquido deve ser maior ou igual a zero.")]
    decimal NetTotal,

    int? ClientId,

    [StringLength(14, ErrorMessage = "CPF deve ter 11 ou 14 caracteres.")]
    string CpfOnInvoice,

    [StringLength(50, ErrorMessage = "Pedido de origem deve ter no máximo 50 caracteres.")]
    string OrderOrigin,

    [StringLength(50, ErrorMessage = "Operador deve ter no máximo 50 caracteres.")]
    string Operator,

    [StringLength(1000, ErrorMessage = "Observação deve ter no máximo 1000 caracteres.")]
    string Observation,

    DateTime OpeningDateTime,

    [RequiredWhenType(nameof(SaleStatus), SaleHeaderStatus.CLOSED, ErrorMessage = "Venda concluída precisa da data/hora de fechamento.")]
    [GreaterThanOrEqualTo(nameof(OpeningDateTime), ErrorMessage = "Data/hora de fechamento não pode ser anterior à abertura.")]
    DateTime? ClosingDateTime
) : BaseModel;
