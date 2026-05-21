
// Campos Obrigatórios:

// Id: integer
// Codigo: string (gerado automaticamente)
// Descricao: string
// Nivel: enum (Grupo, Subgrupo, Conta)
// IdPai: integer (obrigatório para Subgrupo e Conta; nulo para Grupo)
// AceitaLancamento: boolean — sempre true para Nível 3; opcional para Nível 1 e Nível 2
// Natureza: enum (Receita, Custo, Despesa) — obrigatório quando AceitaLancamento = true
// Ativo: boolean
//      Hello, baby         
namespace OpenSale.Model;

public enum AccountChartRegisterLevel
{
    Group,
    Subgroup,
    Account,
}

public enum AccountChartRegisterType
{
    Revenue,
    Cost,
    Expense,
}

public record  AccountChartRegister (
    bool AcceptDirectLauch,
    AccountChartRegisterType AccountChartRegisterType,
    string Description = "",
    AccountChartRegisterLevel AccountChartRegisterLevel = AccountChartRegisterLevel.Account,
    Guid ParentId = new ()
): BaseRecordModel
{
    public string Code => "";
};