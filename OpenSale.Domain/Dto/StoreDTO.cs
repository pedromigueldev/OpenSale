using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StoreDTO (
    [Required(ErrorMessage = "O campo 'CRT' é obrigatório.")]
    [Range(1, 3, ErrorMessage = "O campo 'CRT' deve ser um número inteiro entre 1 e 3.")]
    int Crt,
    [Required] PersonBaseDto PersonBase
);

public static partial class ModelMapper
{
    public static Result<Store, List<ValidationResult>> ToDomain(this StoreDTO self)
    {
        var pbase = self.PersonBase.ToModel();
        if (pbase is List<ValidationResult> results) return results;
        return Store.Create(self.Crt, pbase.Unwrap());
    }

    public static StoreDTO ToDto(this Store self)
    {
        return new StoreDTO(
            self.Crt,
            self.PersonBase.ToDto()
        );
    }
}