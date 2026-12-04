using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record BrandDto(
    int BrandId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 100 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<Brand, List<ValidationResult>> ToDomain(this BrandDto self)
    {
        return Brand.Create(
            self.BrandId,
            self.Description);
    }

    public static BrandDto ToDto(this Brand self) => new(
        self.BrandId,
        self.Description);
}
