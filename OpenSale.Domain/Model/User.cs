using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record User(
    [property: Key]
    [Required(AllowEmptyStrings = false)]
    string UserId,

    [Required(AllowEmptyStrings = false)]
    string UserName,

    [EmailAddress]
    string? Email,

    bool IsActive = true
) : BaseModel;
