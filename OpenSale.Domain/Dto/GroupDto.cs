using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record GroupDto(
    int GroupId,

    int SectionId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Nome' deve conter ao menos 3 caracteres.")]
    string Description,

    ICollection<SubgroupDto> Items
);

public static partial class ModelMapper
{
    public static Result<Group, List<ValidationResult>> ToDomain(this GroupDto self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        ICollection<Subgroup> itemsDomain = [.. self.Items.Select(e => e.ToDomain().Collect(errors, failed, "Items")!)];

        return Combine(Group.Create(
            self.GroupId,
            self.SectionId,
            self.Description,
            itemsDomain), errors, failed);
    }

    public static GroupDto ToDto(this Group self) => new(
        self.GroupId,
        self.SectionId,
        self.Description,
        [.. self.Items.Select(e => e.ToDto())]);
}
