using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record AccountChartRegister(
    [property: Key]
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
) : BaseModel;
