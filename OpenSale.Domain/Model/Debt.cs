using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Debt(
    [property: Key]
    int DebtId,

    [Range(1, int.MaxValue, ErrorMessage = "Fornecedor é obrigatório.")]
    int SupplierId,

    [Range(1, int.MaxValue, ErrorMessage = "Loja é obrigatória.")]
    int StoreId,

    int? AccountChartRegisterId,

    DateTime IssueDate,

    [GreaterThanOrEqualTo(nameof(IssueDate), ErrorMessage = "Data de vencimento não pode ser anterior à data de emissão.")]
    DateTime DueDate,

    [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que zero.")]
    [GreaterThanOrEqualTo(nameof(RemainingBalance), ErrorMessage = "Saldo restante não pode ser maior que o valor.")]
    decimal Amount,

    [Range(0, double.MaxValue, ErrorMessage = "Saldo restante não pode ser negativo.")]
    [MustBeEmptyWhenType(nameof(Situation), DebtSituation.LIQUIDADO, ErrorMessage = "Débito liquidado deve ter saldo restante zero.")]
    decimal RemainingBalance,

    [EnumDataType(typeof(DebtSituation))]
    DebtSituation Situation,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Número do documento é obrigatório.")]
    [StringLength(100, ErrorMessage = "Número do documento deve possuir no máximo 100 caracteres.")]
    string DocumentNumber,

    int CreatedBy,

    string? CreatedByUser,

    [StringLength(500, ErrorMessage = "Observação deve possuir no máximo 500 caracteres.")]
    string? Observation,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(200, ErrorMessage = "Descrição deve possuir no máximo 200 caracteres.")]
    string Description
) : BaseModel;
