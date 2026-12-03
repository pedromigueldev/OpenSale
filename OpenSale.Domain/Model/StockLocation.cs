using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record StockLocation(
    [property: Key]
    int StockLocationId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Loja' é obrigatório.")]
    int StoreId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 200 caracteres.")]
    string Description,

    DateTime? FlowDate
) : BaseModel;
