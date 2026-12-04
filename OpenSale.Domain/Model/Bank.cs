using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Bank(
    [property: Key]
    int BankId,

    ICollection<CurrentAccount> CurrentAccounts,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Nome do banco é obrigatório")]
    [StringLength(50, MinimumLength = 5)]
    string Name = "",

    [Required(AllowEmptyStrings = false, ErrorMessage = "Código do banco é obrigatório")]
    string Code = ""
) : BaseModel;
