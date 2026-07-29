using Microsoft.AspNetCore.Identity;

namespace OpenSale.Model;

public class User : IdentityUser
{
    public bool IsActive { get; set; } = true;
}
