using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public enum CurrentAccountType
{
    [Description("Caixa")]
    CAIXA,
    [Description("Bancária")]
    BANCARIA
}

public class CurrentAccount : BaseModel
{
    public string Name { get; set; } = "";
    public CurrentAccountType Type { get; set; } = CurrentAccountType.CAIXA;
    public bool IsActive { get; set; } = true;
    
    [ForeignKey(nameof(Store))]
    public Guid? StoreId { get; set; }
    public virtual Store? Store { get; set; }

    [ForeignKey(nameof(Bank))]
    public Guid? BankId { get; set; }
    public virtual Bank? Bank { get; set; }
    public string? Agency { get; set; }
    public string? Account { get; set; }
    public string? Operation { get; set; }
    public decimal Balance { get; set; }
    
    public void SetFromDTO(CurrentAccountDTO dto)
    {
        Name = dto.Name;
        Type = dto.Type;
        IsActive = dto.IsActive;
        
        StoreId = null;
        BankId = null;
        Agency = null;
        Account = null;
        Operation = null;
        
        if (Type == CurrentAccountType.CAIXA)
        {
            StoreId = dto.StoreId;
        }
        else if (Type == CurrentAccountType.BANCARIA)
        {
            BankId = dto.BankId;
            Agency = dto.Agency;
            Account = dto.Account;
            Operation = dto.Operation;
        }
        
        UpdatedAt = DateTime.UtcNow;
    }
}