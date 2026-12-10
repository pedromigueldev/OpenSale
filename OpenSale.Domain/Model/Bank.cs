using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor(GenerateOptional = true)]
public partial record Bank(
    ICollection<CurrentAccount> CurrentAccounts,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Nome do banco é obrigatório")]
    [StringLength(50, MinimumLength = 5)]
    string Name = "",

    [property: Key]
    [property: DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required(AllowEmptyStrings = false, ErrorMessage = "Código do banco é obrigatório")]
    string Code = ""
) : BaseModel;
