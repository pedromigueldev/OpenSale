using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StoreDTO(
    int StoreId,

    [Range(1, 3, ErrorMessage = "O campo 'CRT' deve ser um número inteiro entre 1 e 3.")]
    int Crt,

    [Required]
    PersonBaseDto PersonBase
);

public static partial class ModelMapper
{
    public static Result<Store, List<ValidationResult>> ToDomain(this StoreDTO self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        var personBaseDomain = self.PersonBase?.ToDomain().Collect(errors, failed, "PersonBase");

        return Combine(Store.Create(
            self.StoreId,
            self.Crt,
            personBaseDomain!), errors, failed);
    }

    public static StoreDTO ToDto(this Store self) => new(
        self.StoreId,
        self.Crt,
        self.PersonBase.ToDto());
}
