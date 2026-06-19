# API de Vendedores - C# / ASP.NET Core

API REST desenvolvida em C# com ASP.NET Core, aplicando padroes de mercado como Repository e Service Pattern.

## Funcionalidades

- CRUD completo de vendedores (Create, Read, Delete)
- Persistencia de dados com Entity Framework Core e SQLite
- Regra de negocio isolada em camada de Service
- Acesso a dados isolado em camada de Repository

## Tecnologias

- C# / .NET 10
- ASP.NET Core (Minimal APIs)
- Entity Framework Core
- SQLite

## Arquitetura
Program.cs           -> definicao das rotas

VendedorService.cs    -> regras de negocio

VendedorRepository.cs -> acesso ao banco de dados

AppDbContext.cs        -> configuracao do Entity Framework

## Endpoints

| Metodo | Rota                  | Descricao                          |
|--------|------------------------|-------------------------------------|
| GET    | /vendedores            | Lista todos os vendedores           |
| GET    | /vendedores/{id}       | Busca vendedor por ID               |
| GET    | /vendedores/meta       | Lista vendedores que bateram a meta |
| POST   | /vendedores            | Cria um novo vendedor               |
| DELETE | /vendedores/{id}       | Remove um vendedor                  |

## Como rodar

```bash
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5072`