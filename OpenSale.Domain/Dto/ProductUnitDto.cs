using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record ProductUnitDto(
    int ProductUnitId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Sigla' é obrigatório.")]
    [StringLength(5, ErrorMessage = "O campo 'Sigla' deve ter no máximo 5 caracteres.")]
    string DescriptionReduced,

    [StringLength(20, ErrorMessage = "O campo 'Descrição' deve ter no máximo 20 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<ProductUnit, List<ValidationResult>> ToDomain(this ProductUnitDto self)
    {
        return ProductUnit.Create(
            self.ProductUnitId,
            self.DescriptionReduced,
            self.Description);
    }

    public static ProductUnitDto ToDto(this ProductUnit self) => new(
        self.ProductUnitId,
        self.DescriptionReduced,
        self.Description);
}
