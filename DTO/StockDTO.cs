using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

/// <summary>
/// Data Transfer Object for Stock
/// </summary>
public class StockDTO : BaseDTO
{
    /// <summary>
    /// Description of the stock location
    /// </summary>
    [StringLength(200, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 200 caracteres.")]
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.", AllowEmptyStrings = false)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to Store
    /// </summary>
    public Guid? StoreId { get; set; }
}
