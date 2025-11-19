using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class ClientDTO : PersonBaseModelDTO
{
    [Required(ErrorMessage = "O campo 'Limite de Crédito' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Responsável' deve ter no máximo 100 caracteres.")]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Limite de Crédito' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O campo 'Limite de Crédito' deve ser maior ou igual a zero.")]
    public decimal CreditLimit { get; set; }
}
