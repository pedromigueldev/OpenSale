using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

public enum CurrentAccountType
{
    [Description("Caixa")]
    CAIXA,
    [Description("Bancária")]
    BANCARIA
}

[SmartCtor]
public partial record CurrentAccount(
    [property: MustBeEmptyWhenType(
        nameof(Type), CurrentAccountType.BANCARIA,
        "StoreId", nameof(Store),
        "Contas do tipo BANCARIA não devem ter loja vinculada")]
    [property: RequiredWhenType(
        nameof(CurrentAccountType), CurrentAccountType.CAIXA,
        "StoreId", nameof(Store),
        "Loja é obrigatória para contas do tipo CAIXA")]
    int StoreId, ///Id
    [property: MustBeEmptyWhenType(
        nameof(Type), CurrentAccountType.CAIXA,
        "BankId", nameof(Bank),
        "Contas do tipo CAIXA não devem ter banco vinculado")]
    [property:  RequiredWhenType(
        nameof(Type), CurrentAccountType.BANCARIA,
        "BankId", nameof(Bank),
        "Banco é obrigatório para contas do tipo BANCARIA")]
    int BankId, ///Id
    string? Agency,
    string? Account,
    string? Operation,
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Necessário um nome maior que 5 caracteres.")]
    string Name,
    [Required(ErrorMessage = "O campo 'Fator' é obrigatório.", AllowEmptyStrings = false)]
    [Range(typeof(decimal), "0.1", "10000000000000", ErrorMessage = "O fator deve ser maior que 0.")]
    decimal InitialBalance,
    [property: AllowedEnumValues(
        nameof(CurrentAccountType),
        CurrentAccountType.CAIXA,
        CurrentAccountType.BANCARIA,
        ErrorMessage = "Tipo deve ser CAIXA ou BANCARIA")]
    CurrentAccountType CurrentAccountType = CurrentAccountType.CAIXA
) : BaseModel;