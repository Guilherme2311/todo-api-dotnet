# ToDo API - Desafio Técnico

API REST desenvolvida em ASP.NET Core (.NET 8) para gerenciamento de tarefas.

##  Tecnologias utilizadas
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger

##  Funcionalidades
- CRUD de tarefas
- Tipos de tarefa (Normal e Urgente)
- Relacionamento entre entidades
- Seed automático no banco

##  Banco de dados
O projeto utiliza SQL Server com migrations do Entity Framework.

Para criar o banco:

```bash
dotnet ef database update