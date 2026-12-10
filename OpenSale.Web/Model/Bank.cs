using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class Bank : BaseModel
{
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public bool IsActive { get; set; } = true;
    
    public virtual ICollection<CurrentAccount> CurrentAccounts { get; set; } = [];
    
    public void SetFromDTO(BankDTO dto)
    {
        Name = dto.Name;
        Code = dto.Code;
        IsActive = dto.IsActive;
        UpdatedAt = DateTime.UtcNow;
    }
}