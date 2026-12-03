using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CurrentAccountDTO(
    int CurrentAccountId,

    [RequiredWhenType(nameof(CurrentAccountType), CurrentAccountType.CAIXA, ErrorMessage = "Loja é obrigatória para contas do tipo CAIXA")]
    [MustBeEmptyWhenType(nameof(CurrentAccountType), CurrentAccountType.BANCARIA, ErrorMessage = "Contas do tipo BANCARIA não devem ter loja vinculada")]
    int? StoreId,

    [RequiredWhenType(nameof(CurrentAccountType), CurrentAccountType.BANCARIA, ErrorMessage = "Banco é obrigatório para contas do tipo BANCARIA")]
    [MustBeEmptyWhenType(nameof(CurrentAccountType), CurrentAccountType.CAIXA, ErrorMessage = "Contas do tipo CAIXA não devem ter banco vinculado")]
    int? BankId,

    string? Agency,

    string? Account,

    string? Operation,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Nome é obrigatório")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Necessário um nome maior que 5 caracteres.")]
    string Name,

    [Range(typeof(decimal), "0", "10000000000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Saldo inicial não pode ser negativo.")]
    decimal InitialBalance,

    [AllowedEnumValues(CurrentAccountType.CAIXA, CurrentAccountType.BANCARIA, ErrorMessage = "Tipo deve ser CAIXA ou BANCARIA")]
    CurrentAccountType CurrentAccountType = CurrentAccountType.CAIXA
);

public static partial class ModelMapper
{
    public static Result<CurrentAccount, List<ValidationResult>> ToDomain(this CurrentAccountDTO self)
    {
        return CurrentAccount.Create(
            self.CurrentAccountId,
            self.StoreId,
            self.BankId,
            self.Agency,
            self.Account,
            self.Operation,
            self.Name,
            self.InitialBalance,
            self.CurrentAccountType);
    }

    public static CurrentAccountDTO ToDto(this CurrentAccount self) => new(
        self.CurrentAccountId,
        self.StoreId,
        self.BankId,
        self.Agency,
        self.Account,
        self.Operation,
        self.Name,
        self.InitialBalance,
        self.CurrentAccountType);
}
