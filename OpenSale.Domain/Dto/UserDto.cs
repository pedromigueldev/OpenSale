using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record UserDto(
    [Required(AllowEmptyStrings = false)]
    string UserId,

    [Required(AllowEmptyStrings = false)]
    string UserName,

    [EmailAddress]
    string? Email,

    bool IsActive = true
);

public static partial class ModelMapper
{
    public static Result<User, List<ValidationResult>> ToDomain(this UserDto self)
    {
        return User.Create(
            self.UserId,
            self.UserName,
            self.Email,
            self.IsActive);
    }

    public static UserDto ToDto(this User self) => new(
        self.UserId,
        self.UserName,
        self.Email,
        self.IsActive);
}
