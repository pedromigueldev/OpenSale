using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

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

public record class AccountChartRegister (
    bool AcceptDirectLaunch,
    AccountChartRegisterType? AccountChartRegisterType,
    ICollection<AccountChartRegister> AccountChartRegisters,
    string Description = "",
    AccountChartRegisterLevel AccountChartRegisterLevel = AccountChartRegisterLevel.Group
): BaseRecordModel
{
    [ForeignKey("AccountChartRegister")]
    public Guid? ParentId { get; init; }
    public string Code => "";
};

public record ValidationError(string Field, string Message);