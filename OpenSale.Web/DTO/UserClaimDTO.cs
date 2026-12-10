using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class UserClaimDTO : BaseDTO
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string ClaimType { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string ClaimValue { get; set; } = string.Empty;
}
