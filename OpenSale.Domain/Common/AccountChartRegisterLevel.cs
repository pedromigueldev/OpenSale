using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum AccountChartRegisterLevel
{
    [Description("Grupo")]
    Group,
    [Description("Subgrupo")]
    Subgroup,
    [Description("Conta")]
    Account,
}
