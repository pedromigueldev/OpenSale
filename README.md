# OpenSale

Sistema web de retaguarda para varejo: cadastros, tributação, preços, estoque, financeiro e integração com PDVs.

## Stack

- .NET 10, Blazor Server e Web API
- FluentUI Blazor
- EF Core com PostgreSQL
- ASP.NET Identity

## Requisitos

- .NET 10 SDK
- PostgreSQL 18

## Como rodar

Ajuste a connection string `ApiContext` em `appsettings.json` (ou crie um `appsettings.Development.json`) e rode:

```bash
git clone --recurse-submodules <repo-url>
cd ./OpenSale.Web #legacy
dotnet ef database update
dotnet run
```

A documentação da API fica em `/swagger`.

## Licença

[GPL-3.0](LICENSE)
