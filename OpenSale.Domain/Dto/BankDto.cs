
using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record BankDto(
    ICollection<CurrentAccountDTO> CurrentAccounts,
    [Required(AllowEmptyStrings = false), StringLength(50, MinimumLength = 5)] string Name = "",
    [Required(AllowEmptyStrings = false)] string Code = ""
);

public static partial class ModelMapper
{
    public static Result<Bank, List<ValidationResult>> ToDomain(this BankDto self)
    {
        var pbase = self.CurrentAccounts.Select(ToDomain).ToList();
        
        foreach (var item in pbase)
        {
            if (item is List<ValidationResult> results) return results;
        }

        return Bank.Create(new (), [.. pbase.Select(e => e.Unwrap())], self.Name, self.Code);
    }

    public static BankDto ToDto(this Bank self)
    {
        return new BankDto(
            [.. self.CurrentAccounts.Select(ToDto)],
            self.Name,
            self.Code
        );
    }
}