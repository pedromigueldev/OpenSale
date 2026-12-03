using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CestDto(
    int CestId,

    [Range(1, 9999999, ErrorMessage = "O campo 'Código CEST' deve ser um número positivo entre 1 e 9999999.")]
    int Code,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    string Description,

    [MinLength(1, ErrorMessage = "Necessário ao menos 1 NCM.")]
    ICollection<int> NCMIds
);

public static partial class ModelMapper
{
    public static Result<Cest, List<ValidationResult>> ToDomain(this CestDto self)
    {
        return Cest.Create(
            self.CestId,
            self.Code,
            self.Description,
            self.NCMIds);
    }

    public static CestDto ToDto(this Cest self) => new(
        self.CestId,
        self.Code,
        self.Description,
        self.NCMIds);
}
