using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record DebtDto(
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
);

public static partial class ModelMapper
{
    public static Result<Debt, List<ValidationResult>> ToDomain(this DebtDto self)
    {
        return Debt.Create(
            self.DebtId,
            self.SupplierId,
            self.StoreId,
            self.AccountChartRegisterId,
            self.IssueDate,
            self.DueDate,
            self.Amount,
            self.RemainingBalance,
            self.Situation,
            self.DocumentNumber,
            self.CreatedBy,
            self.CreatedByUser,
            self.Observation,
            self.Description);
    }

    public static DebtDto ToDto(this Debt self) => new(
        self.DebtId,
        self.SupplierId,
        self.StoreId,
        self.AccountChartRegisterId,
        self.IssueDate,
        self.DueDate,
        self.Amount,
        self.RemainingBalance,
        self.Situation,
        self.DocumentNumber,
        self.CreatedBy,
        self.CreatedByUser,
        self.Observation,
        self.Description);
}
