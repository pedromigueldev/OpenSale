using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SubgroupDto(
    int SubgroupId,

    int GroupId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<Subgroup, List<ValidationResult>> ToDomain(this SubgroupDto self)
    {
        return Subgroup.Create(
            self.SubgroupId,
            self.GroupId,
            self.Description);
    }

    public static SubgroupDto ToDto(this Subgroup self) => new(
        self.SubgroupId,
        self.GroupId,
        self.Description);
}
