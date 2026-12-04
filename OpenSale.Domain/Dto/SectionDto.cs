using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SectionDto(
    int SectionId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [MinLength(3, ErrorMessage = "O campo 'Descrição' deve conter ao menos 3 caracteres.")]
    string Description,

    ICollection<GroupDto> Groups
);

public static partial class ModelMapper
{
    public static Result<Section, List<ValidationResult>> ToDomain(this SectionDto self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        ICollection<Group> groupsDomain = [.. self.Groups.Select(e => e.ToDomain().Collect(errors, failed, "Groups")!)];

        return Combine(Section.Create(
            self.SectionId,
            self.Description,
            groupsDomain), errors, failed);
    }

    public static SectionDto ToDto(this Section self) => new(
        self.SectionId,
        self.Description,
        [.. self.Groups.Select(e => e.ToDto())]);
}
