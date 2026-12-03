using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Supplier(
    [property: Key]
    int SupplierId,

    [EnumDataType(typeof(TaxType), ErrorMessage = "O campo 'Optante' é inválido.")]
    TaxType TaxType,

    bool IsTransportCompany,

    [Required]
    PersonBase PersonBase
) : BaseModel;
