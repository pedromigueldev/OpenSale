using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record TableADto(
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [StringLength(1, ErrorMessage = "O campo 'Código' deve ter 1 caractere.")]
    string TableAId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<TableA, List<ValidationResult>> ToDomain(this TableADto self)
    {
        return TableA.Create(
            self.TableAId,
            self.Description);
    }

    public static TableADto ToDto(this TableA self) => new(
        self.TableAId,
        self.Description);
}
