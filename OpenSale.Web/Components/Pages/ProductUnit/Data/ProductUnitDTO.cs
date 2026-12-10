using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Web.DTO;

public class ProductUnitDTO : BaseDTO
{ 
    [Column(TypeName = "varchar(5)")]
    [Required(ErrorMessage = "O campo 'Sigla' é obrigatória.")]
    [StringLength(5, ErrorMessage = "O campo 'Sigla' deve ter no máximo 3 caracteres.")]
    public string DescriptionReduced { get; set; } = String.Empty;

    [Column(TypeName = "varchar(20)")]
    [StringLength(20, ErrorMessage = "O campo 'Descrição' deve ter no máximo 20 caracteres.")]
    public string Description { get; set; } = string.Empty;
}