using Microsoft.AspNetCore.Identity;

namespace OpenSale.Domain.Model;

public class User : IdentityUser
{
    public bool IsActive { get; set; } = true;
}
