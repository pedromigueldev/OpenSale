using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Store(
    [property: Key]
    int StoreId,

    [Range(1, 3, ErrorMessage = "O campo 'CRT' deve ser um número inteiro entre 1 e 3.")]
    int Crt,

    [Required]
    PersonBase PersonBase
) : BaseModel;
