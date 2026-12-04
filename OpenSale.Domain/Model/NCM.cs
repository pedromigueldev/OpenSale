using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record NCM(
    [property: Key]
    int NCMId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Código NCM' é obrigatório.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O campo 'Código NCM' deve conter exatamente 8 caracteres.")]
    string Code,

    [Range(0, int.MaxValue, ErrorMessage = "O campo 'Exceção' deve ser um número positivo.")]
    int Exeption,

    [Range(0, int.MaxValue, ErrorMessage = "O campo 'Tipo' deve ser um número positivo.")]
    int Type,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    string Description,

    [Range(0, 100, ErrorMessage = "A 'Aliquota Federal' deve estar entre 0 e 100.")]
    decimal FederalTaxRate,

    [Range(0, 100, ErrorMessage = "A 'Aliquota Estadual' deve estar entre 0 e 100.")]
    decimal StateTaxRate,

    [Range(0, 100, ErrorMessage = "A 'Aliquota Municipal' deve estar entre 0 e 100.")]
    decimal CityTaxRate,

    DateTime InitialTerm,

    [GreaterThanOrEqualTo(nameof(InitialTerm), ErrorMessage = "A vigência final não pode ser anterior à vigência inicial.")]
    DateTime EndTerm,

    [StringLength(200, ErrorMessage = "O campo 'Serial' pode ter no máximo 200 caracteres.")]
    string Serial,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Versão' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Versão' pode ter no máximo 100 caracteres.")]
    string Version,

    [StringLength(200, ErrorMessage = "O campo 'Origem' pode ter no máximo 200 caracteres.")]
    string Origin
) : BaseModel;
