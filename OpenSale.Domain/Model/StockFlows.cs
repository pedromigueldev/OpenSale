using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record StockFlows(
    [property: Key]
    int StockFlowsId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Estoque' é obrigatório.")]
    int StockId,

    DateTime FlowDate,

    [property: Column(TypeName = "decimal(18,4)")]
    decimal Quantity,

    [EnumDataType(typeof(FlowKind), ErrorMessage = "O campo 'Tipo de Movimento' é inválido.")]
    FlowKind FlowKind,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Usuário' é obrigatório.")]
    string UserId,

    [StringLength(200, ErrorMessage = "O campo 'Documento' deve ter no máximo 200 caracteres.")]
    string Doc,

    string? Observation
) : BaseModel;
