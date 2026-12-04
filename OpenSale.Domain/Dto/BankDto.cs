using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record BankDto(
    int BankId,

    ICollection<CurrentAccountDTO> CurrentAccounts,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Nome do banco é obrigatório")]
    [StringLength(50, MinimumLength = 5)]
    string Name = "",

    [Required(AllowEmptyStrings = false, ErrorMessage = "Código do banco é obrigatório")]
    string Code = ""
);

public static partial class ModelMapper
{
    public static Result<Bank, List<ValidationResult>> ToDomain(this BankDto self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        ICollection<CurrentAccount> currentAccountsDomain = [.. self.CurrentAccounts.Select(e => e.ToDomain().Collect(errors, failed, "CurrentAccounts")!)];

        return Combine(Bank.Create(
            self.BankId,
            currentAccountsDomain,
            self.Name,
            self.Code), errors, failed);
    }

    public static BankDto ToDto(this Bank self) => new(
        self.BankId,
        [.. self.CurrentAccounts.Select(e => e.ToDto())],
        self.Name,
        self.Code);
}
