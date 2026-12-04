using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum CurrentAccountType
{
    [Description("Caixa")]
    CAIXA,
    [Description("Bancária")]
    BANCARIA
}
