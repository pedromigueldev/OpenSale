using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StockFlowsDto(
    int StockFlowsId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Estoque' é obrigatório.")]
    int StockId,

    DateTime FlowDate,

    decimal Quantity,

    [EnumDataType(typeof(FlowKind), ErrorMessage = "O campo 'Tipo de Movimento' é inválido.")]
    FlowKind FlowKind,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Usuário' é obrigatório.")]
    string UserId,

    [StringLength(200, ErrorMessage = "O campo 'Documento' deve ter no máximo 200 caracteres.")]
    string Doc,

    string? Observation
);

public static partial class ModelMapper
{
    public static Result<StockFlows, List<ValidationResult>> ToDomain(this StockFlowsDto self)
    {
        return StockFlows.Create(
            self.StockFlowsId,
            self.StockId,
            self.FlowDate,
            self.Quantity,
            self.FlowKind,
            self.UserId,
            self.Doc,
            self.Observation);
    }

    public static StockFlowsDto ToDto(this StockFlows self) => new(
        self.StockFlowsId,
        self.StockId,
        self.FlowDate,
        self.Quantity,
        self.FlowKind,
        self.UserId,
        self.Doc,
        self.Observation);
}
