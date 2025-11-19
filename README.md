# DioTivit Tarefas API

API de gerenciamento de tarefas construída em .NET (ASP.NET Core) com arquitetura limpa (DDD) e persistência no SQL Server via Entity Framework Core.

## Visão Geral
- Endpoints REST para CRUD de tarefas, seguindo o desafio da DIO.
- Arquitetura em camadas: Domain, Application, Infrastructure, Api.
- Migrações EF aplicadas automaticamente e orquestradas via Docker Compose.
- Compose com `sqlserver`, `migrator`, `api` e `sqlpad` (manager web opcional).

## Arquitetura
- `Domain`: Entidades, Enums, Value Objects e contratos de repositório.
- `Application`: DTOs e Casos de Uso (interfaces + implementação).
- `Infrastructure`: EF Core (DbContext, mapeamentos, repositórios, migrations).
- `Api`: ASP.NET Core, DI, Swagger, controllers.

## Requisitos
- Docker e Docker Compose
- .NET SDK 7 (para desenvolvimento local)

## Configuração de Ambiente
1. Copie `.env.example` para `.env` e ajuste valores:
   - `SA_PASSWORD`, `MSSQL_DATABASE`, `MSSQL_USER`, `MSSQL_PASSWORD`
   - `SQLPAD_ADMIN_EMAIL`, `SQLPAD_ADMIN_PASSWORD`
   - `ConnectionStrings__Default` já aponta para o host `sqlserver` no Compose

## Subir com Docker Compose
### Passo a passo
1. Build e up com variáveis de ambiente:
   ```sh
   docker compose --env-file .env up -d --build
   ```
2. Aguardar o pull do SQL Server e a execução do serviço `migrator` que aplica as migrações.
3. Acessos:
   - API: `http://localhost:8080/swagger`
   - SQLPad: `http://localhost:3000`

### Serviços
- `sqlserver`: Banco SQL Server 2022
- `migrator`: container SDK que aplica `dotnet ef database update` usando o código montado por volume
- `api`: API publicada sobre `aspnet:7.0`, porta `8080`
- `sqlpad`: UI web para consultas SQL

## Migrações (EF Core)
### No Docker Compose
- O serviço `migrator` executa automaticamente:
  ```sh
  dotnet restore && dotnet build
  dotnet tool install -g dotnet-ef
  dotnet ef database update --project src/Infrastructure/DioTivit.Tarefas.Infrastructure.csproj --startup-project src/Api/DioTivit.Tarefas.Api.csproj
  ```

### Localmente (opcional)
1. Gerar uma nova migration:
   ```sh
   dotnet ef migrations add <NomeDaMigration> --project src/Infrastructure/DioTivit.Tarefas.Infrastructure.csproj --startup-project src/Api/DioTivit.Tarefas.Api.csproj --output-dir Migrations
   ```
2. Atualizar o banco:
   ```sh
   dotnet ef database update --project src/Infrastructure/DioTivit.Tarefas.Infrastructure.csproj --startup-project src/Api/DioTivit.Tarefas.Api.csproj
   ```

## Endpoints
- `GET /Tarefa/{id}`
- `PUT /Tarefa/{id}`
- `DELETE /Tarefa/{id}`
- `GET /Tarefa/ObterTodos`
- `GET /Tarefa/ObterPorTitulo?titulo=...`
- `GET /Tarefa/ObterPorData?data=YYYY-MM-DD`
- `GET /Tarefa/ObterPorStatus?status=Pendente|Finalizado`
- `POST /Tarefa` (schema conforme o desafio)

## Desenvolvimento local
1. Restaurar e buildar:
   ```sh
   dotnet restore
   dotnet build
   ```
2. Executar API:
   ```sh
   dotnet run --project src/Api/DioTivit.Tarefas.Api.csproj
   ```
3. Ajuste a connection string em `src/Api/appsettings.json` conforme seu ambiente local.

## Boas Práticas
- Nunca versionar `.env` com segredos reais; use `.env.example`.
- Mantenha validações no domínio e use casos de uso para regras de aplicação.
- Evite lógica de negócio em controllers.