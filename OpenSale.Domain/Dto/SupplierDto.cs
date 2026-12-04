using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SupplierDto(
    int SupplierId,

    [EnumDataType(typeof(TaxType), ErrorMessage = "O campo 'Optante' é inválido.")]
    TaxType TaxType,

    bool IsTransportCompany,

    [Required]
    PersonBaseDto PersonBase
);

public static partial class ModelMapper
{
    public static Result<Supplier, List<ValidationResult>> ToDomain(this SupplierDto self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        var personBaseDomain = self.PersonBase?.ToDomain().Collect(errors, failed, "PersonBase");

        return Combine(Supplier.Create(
            self.SupplierId,
            self.TaxType,
            self.IsTransportCompany,
            personBaseDomain!), errors, failed);
    }

    public static SupplierDto ToDto(this Supplier self) => new(
        self.SupplierId,
        self.TaxType,
        self.IsTransportCompany,
        self.PersonBase.ToDto());
}
