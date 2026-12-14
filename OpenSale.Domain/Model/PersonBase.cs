using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record PersonBase(
    [EnumDataType(typeof(PersonType))]
    PersonType PersonType,

    [Phone]
    [StringLength(20)]
    string? Whatsapp,

    [EmailAddress]
    [StringLength(254)]
    string? Email,

    [StringLength(18, MinimumLength = 11)]
    string Document = "",

    [StringLength(20)]
    string SecondaryDocument = "",

    [Required]
    [StringLength(150, MinimumLength = 2)]
    string Name = "",

    [StringLength(50)]
    string ShortName = "",

    [StringLength(9, MinimumLength = 8)]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "ZipCode must be in the format 00000-000 or 00000000.")]
    string ZipCode = "",

    [StringLength(200)]
    string StreetName = "",

    [StringLength(20)]
    string Number = "",

    [StringLength(100)]
    string Neighborhood = "",

    [StringLength(2, MinimumLength = 2)]
    string State = "",

    [StringLength(100)]
    string City = "",

    [StringLength(100)]
    string Country = "",

    [StringLength(7, MinimumLength = 7)]
    [RegularExpression(@"^\d{7}$", ErrorMessage = "IbgeId must contain exactly 7 digits.")]
    string IbgeId = "",

    [Phone]
    [StringLength(20)]
    string Phone = ""
);
