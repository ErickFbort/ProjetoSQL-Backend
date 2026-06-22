# H&E — Backend (ASP.NET Core / C#)

API REST do sistema de Gestão de Processos Aéreos da H&E, migrada do antigo
`api.php` para **C# com ASP.NET Core + Entity Framework Core (Pomelo/MySQL)**.

Faz parte de um projeto dividido em duas pastas:

- **ProjetoSQL-Backend/** — esta API (C#)
- **ProjetoSQL-Front/** — front-end Angular

## Pré-requisitos

- .NET SDK 10
- MySQL com o banco `processos_aereos` (mesmo schema do projeto original).
  O script de criação está em `../ProjetoSQL/database.sql`:

  ```bash
  mysql -u root -p < ../ProjetoSQL/database.sql
  ```

## Configuração

A string de conexão fica em `appsettings.json` → `ConnectionStrings:MySql`
(padrão: `server=localhost;port=3306;database=processos_aereos;user=root;password=1234;`).

## Como rodar

```bash
dotnet run --launch-profile http   # http://localhost:5236
```

> Sem o MySQL no ar a API responde 500; nesse caso o front Angular entra
> automaticamente em "modo local" (localStorage) para continuar demonstrável.

## Endpoints

| Método | Rota                    | Descrição                          |
|--------|-------------------------|------------------------------------|
| GET    | `/api/processos`        | Lista (aceita `?search=termo`)     |
| GET    | `/api/processos/{id}`   | Busca por ID                       |
| POST   | `/api/processos`        | Cria                               |
| PUT    | `/api/processos/{id}`   | Atualiza                           |
| DELETE | `/api/processos/{id}`   | Exclui                             |
| GET    | `/api/empresas`         | Lista empresas                     |
| GET    | `/api/responsaveis`     | Lista responsáveis                 |

As respostas usam JSON em **snake_case** (`numero_processo`, `empresa_nome`, …),
mantendo o mesmo contrato que o front já consumia do PHP.

## Estrutura

```
Models/        Empresa, Responsavel, ProcessoAereo (mapeados às tabelas existentes)
Data/          AppDbContext (EF Core)
Dtos/          ProcessoInputDto / ProcessoResponseDto
Controllers/   ProcessosController, EmpresasController, ResponsaveisController
Program.cs     DbContext MySQL + CORS (localhost:4200) + JSON snake_case
```

## CORS

Liberado para `http://localhost:4200` (Angular em dev). Ajuste em `Program.cs`
caso o front rode em outra origem.
