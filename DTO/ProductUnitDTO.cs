using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.DTO;

public class ProductUnitDTO : BaseDTO
{ 
    [Column(TypeName = "varchar(5)")]
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(5, ErrorMessage = "O campo 'Descrição' deve ter no máximo 3 caracteres.")]
    public string Description { get; set; } = String.Empty;
}