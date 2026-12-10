using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class RoleDTO : BaseDTO
{
    [Required]
    [StringLength(256)]
    public string Name { get; set; } = string.Empty;
    public string? NormalizedName { get; set; }
}
