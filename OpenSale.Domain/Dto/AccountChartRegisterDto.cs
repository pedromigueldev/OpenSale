using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record AccountChartRegisterDto(
    int AccountChartRegisterId,

    [RequiredWhenType(nameof(Level), AccountChartRegisterLevel.Subgroup, ErrorMessage = "Parente é obrigatório para Subgrupo")]
    [RequiredWhenType(nameof(Level), AccountChartRegisterLevel.Account, ErrorMessage = "Parente é obrigatório para Conta")]
    [MustBeEmptyWhenType(nameof(Level), AccountChartRegisterLevel.Group, ErrorMessage = "Grupo não pode ter um parente")]
    int? ParentId,

    string Code,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição é obrigatória")]
    string Description,

    [EnumDataType(typeof(AccountChartRegisterLevel))]
    AccountChartRegisterLevel Level,

    bool AcceptDirectLaunch,

    [RequiredWhenType(nameof(AcceptDirectLaunch), true, ErrorMessage = "Natureza é obrigatória quando o lançamento é direto")]
    [RequiredWhenType(nameof(Level), AccountChartRegisterLevel.Account, ErrorMessage = "Natureza é obrigatória para Conta")]
    AccountChartRegisterType? Nature
);

public static partial class ModelMapper
{
    public static Result<AccountChartRegister, List<ValidationResult>> ToDomain(this AccountChartRegisterDto self)
    {
        return AccountChartRegister.Create(
            self.AccountChartRegisterId,
            self.ParentId,
            self.Code,
            self.Description,
            self.Level,
            self.AcceptDirectLaunch,
            self.Nature);
    }

    public static AccountChartRegisterDto ToDto(this AccountChartRegister self) => new(
        self.AccountChartRegisterId,
        self.ParentId,
        self.Code,
        self.Description,
        self.Level,
        self.AcceptDirectLaunch,
        self.Nature);
}
