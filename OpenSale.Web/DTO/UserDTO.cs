using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class UserDTO : BaseDTO
{
    [Required(ErrorMessage = "O campo Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O campo Email deve ser um endereço de email válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Nome de Usuário é obrigatório.")]
    [StringLength(256)]
    [RegularExpression(@"^\S+$", ErrorMessage = "O campo Nome de Usuário não pode conter espaços.")]
    public string UserName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Telefone deve ser um número de telefone válido.")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'Telefone' deve estar no formato (99) 99999-9999.")]
    public string? PhoneNumber { get; set; }

    public bool EmailConfirmed { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public bool LockoutEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool IsActive { get; set; }

    public List<string> Roles { get; set; } = new();
    public int AccessFailedCount { get; set; }
}
