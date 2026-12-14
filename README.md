# OpenSale

Sistema web de retaguarda para varejo: cadastros, tributação, preços, estoque, financeiro e integração com PDVs.

## Estrutura

| Projeto | Descrição |
|---|---|
| `OpenSale.Domain` | Modelos e DTOs imutáveis (`record` com `[SmartCtor]`), validação e mapeamento |
| `OpenSale.ERP` | Novo sistema: Blazor Server + Web API (`api/v1/...`) sobre o `OpenSale.Domain` |
| `OpenSale.Web` | Sistema legado, sendo portado para o `OpenSale.ERP` ([#37](https://github.com/pedromigueldev/OpenSale/issues/37)) |
| `OpenSale.Vendor` | Submódulos: [SmartCtor](https://github.com/pedromigueldev/SmartCtor) e [immutable-domain-tools](https://github.com/zoran-horvat/immutable-domain-tools) |

## Stack

- .NET 11, Blazor Server e Web API
- FluentUI Blazor
- EF Core: SQLite no `OpenSale.ERP`, PostgreSQL no `OpenSale.Web`
- ASP.NET Identity
- xUnit + Moq

## Requisitos

- .NET 11 SDK
- `dotnet-ef` (`dotnet tool install --global dotnet-ef`)
- PostgreSQL 18, apenas para o `OpenSale.Web`

## Como rodar

```bash
git clone --recurse-submodules <repo-url>
cd OpenSale/OpenSale.ERP
dotnet ef database update
dotnet run
```

O banco SQLite (`OpenSale.db`) é criado na pasta do projeto. Na inicialização, o app popula as tabelas de referência (bancos, estados e cidades, origem e CST do ICMS) a partir dos CSVs em `Seed/`.

Se o repositório já foi clonado sem os submódulos, rode `git submodule update --init`.

### OpenSale.Web (legado)

Ajuste a connection string `ApiContext` em `appsettings.json` (ou crie um `appsettings.Development.json`) e rode `dotnet ef database update` e `dotnet run` dentro de `OpenSale.Web`. A documentação da API fica em `/swagger`.

## Testes

```bash
dotnet test OpenSale.ERP
```

Os testes ficam ao lado de cada feature (`Features/<Feature>/<Feature>Test.cs`) e são removidos do build em `Release`.

## Convenção de nomes

- Código em inglês.
- Siglas fiscais brasileiras mantêm o nome oficial: `Icms`, `Cst`, `Csosn`, `Cfop`, `Ncm`, `Cest`, `PisCofins`.
- Nada de tradução palavra por palavra: `IcmsOrigin` (Tabela A), `IcmsCst` (Tabela B), `PisCofinsCst` (Tabela B PIS/COFINS), `TaxRule` (Tributação), `PisCofinsTaxRule` (Impostos Federais).
- Operações de entrada e saída usam `Inbound` e `Outbound`.
- Mensagens de validação e textos de UI ficam em português.

## Licença

[GPL-3.0](LICENSE)
