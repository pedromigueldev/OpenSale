using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record EAN(
    [property: Key]
    int EANId,

    int ProductId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código EAN' é obrigatório.")]
    [Ean]
    string EANString,

    [Range(0, double.MaxValue, ErrorMessage = "O fator deve ser maior ou igual a 0.")]
    decimal Factor,

    bool IsTaxValid
) : BaseModel;
