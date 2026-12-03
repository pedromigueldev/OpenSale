using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum PersonType
{
    [Description("Pessoa física")]
    NaturalPerson,
    [Description("Pessoa jurídica")]
    LegalPerson
}
