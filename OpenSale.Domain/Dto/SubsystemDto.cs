using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SubsystemDto(
    int SubsystemId,

    [Range(1, int.MaxValue, ErrorMessage = "Loja é obrigatória.")]
    int StoreId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "MachineName é obrigatório.")]
    [StringLength(100, ErrorMessage = "Nome da máquina deve possuir no máximo 100 caracteres.")]
    string MachineName,

    [NotEmptyGuid(ErrorMessage = "API Key é obrigatória.")]
    Guid APIKey,

    [StringLength(500, ErrorMessage = "Descrição deve possuir no máximo 500 caracteres.")]
    string? Description,

    [StringLength(50, ErrorMessage = "Versão deve possuir no máximo 50 caracteres.")]
    [RegularExpression(@"^\d+\.\d+\.\d+$", ErrorMessage = "Versão deve estar no formato 0.0.0.")]
    string? Version,

    bool IsActive
);

public static partial class ModelMapper
{
    public static Result<Subsystem, List<ValidationResult>> ToDomain(this SubsystemDto self)
    {
        return Subsystem.Create(
            self.SubsystemId,
            self.StoreId,
            self.MachineName,
            self.APIKey,
            self.Description,
            self.Version,
            self.IsActive);
    }

    public static SubsystemDto ToDto(this Subsystem self) => new(
        self.SubsystemId,
        self.StoreId,
        self.MachineName,
        self.APIKey,
        self.Description,
        self.Version,
        self.IsActive);
}
