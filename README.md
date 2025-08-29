# Trilha .NET - API e Entity Framework (DIO) — Implementação Completa

Implementação completa do desafio **trilha-net-api-desafio** usando **ASP.NET Core 8 Web API** e **Entity Framework Core** com **SQLite** por padrão (pode trocar para SQL Server se preferir).

## Como executar localmente

1. **Requisitos:** .NET 8 SDK
2. **Restaurar dependências e criar DB**
   ```bash
   dotnet restore
   dotnet build
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
3. **Rodar**
   ```bash
   dotnet run
   ```
4. Acesse o **Swagger**: `https://localhost:5001/swagger` (ou a porta exibida no console).

> **Banco:** por padrão usa SQLite `organizador.db`. Para SQL Server, troque a connection string em `appsettings.json` e o provider em `Program.cs` (`UseSqlServer`).

## Endpoints (conforme enunciado)
- `GET /Tarefa/{id}`
- `PUT /Tarefa/{id}`
- `DELETE /Tarefa/{id}`
- `GET /Tarefa/ObterTodos`
- `GET /Tarefa/ObterPorTitulo?titulo=...`
- `GET /Tarefa/ObterPorData?data=YYYY-MM-DD`
- `GET /Tarefa/ObterPorStatus?status=Pendente|Finalizado`
- `POST /Tarefa`

### Schema de Tarefa (request body)
```json
{
  "id": 0,
  "titulo": "string",
  "descricao": "string",
  "data": "2022-06-08T00:00:00",
  "status": "Pendente"
}
```

## Estrutura
```
TrilhaApiDesafio/
  Context/OrganizadorContext.cs
  Controllers/TarefaController.cs
  Models/Tarefa.cs
  Program.cs
  TrilhaApiDesafio.csproj
  appsettings.json
  appsettings.Development.json
```
