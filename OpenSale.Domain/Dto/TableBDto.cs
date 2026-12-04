using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record TableBDto(
    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código' é obrigatório.")]
    [StringLength(2, ErrorMessage = "O campo 'Código' deve ter no máximo 2 caracteres.")]
    string TableBId,

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    string Description
);

public static partial class ModelMapper
{
    public static Result<TableB, List<ValidationResult>> ToDomain(this TableBDto self)
    {
        return TableB.Create(
            self.TableBId,
            self.Description);
    }

    public static TableBDto ToDto(this TableB self) => new(
        self.TableBId,
        self.Description);
}
