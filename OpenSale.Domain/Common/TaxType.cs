using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum TaxType
{
    [Description("SIMPLES NACIONAL")]
    SIMPLES_NACIONAL,

    [Description("EXCESSO SUBLIMITE")]
    SIMPLES_NACIONAL_EXCESSO_SUBLIMITE,

    [Description("NORMAL")]
    NORMAL,
}
