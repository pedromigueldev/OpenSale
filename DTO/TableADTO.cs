using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.DTO;

public class TableADTO : BaseDTO
{ 
    [Required(ErrorMessage = "O campo 'Código' é obrigatória.")]
    [StringLength(2, ErrorMessage = "O campo 'Código' deve ter no máximo 2 caracteres.")]
    public string Code { get; set; } = string.Empty;

    [Column(TypeName = "varchar(200)")]
    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;
}