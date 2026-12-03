using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StockLocationDto(
    int StockLocationId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Loja' é obrigatório.")]
    int StoreId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 200 caracteres.")]
    string Description,

    DateTime? FlowDate
);

public static partial class ModelMapper
{
    public static Result<StockLocation, List<ValidationResult>> ToDomain(this StockLocationDto self)
    {
        return StockLocation.Create(
            self.StockLocationId,
            self.StoreId,
            self.Description,
            self.FlowDate);
    }

    public static StockLocationDto ToDto(this StockLocation self) => new(
        self.StockLocationId,
        self.StoreId,
        self.Description,
        self.FlowDate);
}
