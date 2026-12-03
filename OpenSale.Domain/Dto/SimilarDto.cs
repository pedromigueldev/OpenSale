using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SimilarDto(
    int SimilarId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 100 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<Similar, List<ValidationResult>> ToDomain(this SimilarDto self)
    {
        return Similar.Create(
            self.SimilarId,
            self.Description);
    }

    public static SimilarDto ToDto(this Similar self) => new(
        self.SimilarId,
        self.Description);
}
