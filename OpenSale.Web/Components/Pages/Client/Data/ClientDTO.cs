using System.ComponentModel.DataAnnotations;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Components.Pages.Client.Data;

public class ClientDTO : PersonBaseModelDTO
{
    [StringLength(100, ErrorMessage = "O campo 'Responsável' deve ter no máximo 100 caracteres.")]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Limite de Crédito' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O campo 'Limite de Crédito' deve ser maior ou igual a zero.")]
    public decimal CreditLimit { get; set; }

    public void SetFromDTO(ClientDTO dto)
    {
        this.SetBaseModelFromDTO(dto);
        this.ContactName = dto.ContactName;
        this.CreditLimit = dto.CreditLimit;
    }
}
