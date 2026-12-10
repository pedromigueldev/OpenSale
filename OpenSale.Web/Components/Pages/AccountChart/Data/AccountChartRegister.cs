using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public enum AccountChartRegisterLevel
{
    [Description("Grupo")]
    Group,
    [Description("Subgrupo")]
    Subgroup,
    [Description("Conta")]
    Account,
}

public enum AccountChartRegisterType
{
    [Description("Receita")]
    Revenue,
    [Description("Custo")]
    Cost,
    [Description("Despesa")]
    Expense,
}

public enum AccountChartFlow
{
    [Description("Liquidação de Contas a Pagar")]
    AccountsPayableSettlement,
    [Description("Liquidação de Contas a Receber")]
    AccountsReceivableSettlement
}

public enum AccountChartDirection
{
    [Description("Entrada")]
    Inflow,
    [Description("Saída")]
    Outflow
}

public class AccountChartRegister : BaseModel
{
    public string Description { get; set; } = "";
    public AccountChartRegisterLevel AccountChartRegisterLevel { get; set; } = AccountChartRegisterLevel.Group;
    public bool AcceptDirectLaunch { get; set; }
    public AccountChartRegisterType? AccountChartRegisterType { get; set; }
    
    [ForeignKey(nameof(Parent))]
    public Guid? ParentId { get; set; }
    public virtual AccountChartRegister? Parent { get; set; }
    
    public string Code { get; set; } = "";
    
    public virtual ICollection<AccountChartRegister> AccountChartRegisters { get; set; } = new List<AccountChartRegister>();
    
    public void SetFromDTO(AccountChartRegisterDTO dto)
    {
        Description = dto.Description;
        AccountChartRegisterLevel = dto.Level;
        AcceptDirectLaunch = dto.AcceptDirectLaunch;
        AccountChartRegisterType = dto.Nature;
        Code = dto.Code;
        UpdatedAt = DateTime.UtcNow;
    }
}