using Microsoft.AspNetCore.Identity;

namespace OpenSale.Web.Model;

public class User : IdentityUser
{
    public bool IsActive { get; set; } = true;
}
