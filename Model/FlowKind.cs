using System.ComponentModel;

namespace OpenSale.Model;

public enum FlowKind
{
    [Description("Ajuste Manual")]
    Adjust,

    [Description("Requisição entre Locais")]
    Request,

    [Description("Venda PDV")]
    Sale,

    [Description("Entrada por NF-e")]
    EntryInvoice,

    [Description("Devolução")]
    Return,

    [Description("Transferência")]
    Transfer,

    [Description("Baixa por Perda/Avaria")]
    Loss,

    [Description("Inventário")]
    Inventory,
    [Description("Liquidação de Contas a Pagar")]
    AccountsPayableSettlement,
    [Description("Liquidação de Contas a Receber")]
    AccountsReceivableSettlement
}
