using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record EANDto(
    int EANId,

    int ProductId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código EAN' é obrigatório.")]
    [Ean]
    string EANString,

    [Range(0, double.MaxValue, ErrorMessage = "O fator deve ser maior ou igual a 0.")]
    decimal Factor,

    bool IsTaxValid
);

public static partial class ModelMapper
{
    public static Result<EAN, List<ValidationResult>> ToDomain(this EANDto self)
    {
        return EAN.Create(
            self.EANId,
            self.ProductId,
            self.EANString,
            self.Factor,
            self.IsTaxValid);
    }

    public static EANDto ToDto(this EAN self) => new(
        self.EANId,
        self.ProductId,
        self.EANString,
        self.Factor,
        self.IsTaxValid);
}
