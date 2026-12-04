# GestaoProdutosApi

Sistema Full-Stack de Gestão de Produtos e Categorias desenvolvido em **ASP.NET Core Web API (.NET 8.0)**, **Entity Framework Core (SQL Server)**, **Autenticação JWT** e interface web responsiva em **Bootstrap 5 + JavaScript puro**.

---

## Arquitetura em Camadas

```text
GestaoProdutosApi/
├── Controllers/        # Roteamento HTTP, validação de DTOs e Status Codes padronizados
├── DTOs/               # Contratos de entrada/saída (Auth, Categorias, Produtos, Erros)
├── Models/             # Entidades de domínio e validações customizadas (Validations/)
├── Data/               # AppDbContext (Fluent API + Seed inicial) e Migrations
├── Repositories/       # Isolamento do DbContext e operações assíncronas EF Core
├── Services/           # Regras de negócio, hash PBKDF2, geração JWT e mapeamentos
├── Middlewares/        # ExceptionHandlingMiddleware global com respostas JSON
└── wwwroot/            # Interface Web responsiva (HTML5, CSS3, JS Fetch API, Bootstrap 5)

GestaoProdutosApi.Tests/   # [Opcional] Pirâmide de Testes implementada como garantia extra de qualidade e segurança
├── UnitTests/          # Testes unitários isolados de Services e validações (xUnit + Moq)
├── IntegrationTests/   # Testes do pipeline HTTP completo via WebApplicationFactory<Program>
└── E2ETests/           # Jornada ponta a ponta + auditoria de contrato Front-End <-> API
```

> **Nota sobre os testes:** A suíte `GestaoProdutosApi.Tests` (Pirâmide de Testes completa) foi implementada **de maneira opcional**, não sendo obrigatória para o escopo principal, com o objetivo de adicionar uma camada extra de segurança, validação de contratos HTTP e prevenção contra regressões.

---

## Configuração do Banco de Dados e Migrations

> **Modo de execução local:** em `Development` (perfil padrão do `dotnet run`), `appsettings.Development.json` define `"UseInMemoryDatabase": true`, permitindo rodar e testar a aplicação **sem SQL Server instalado** (dados iniciais carregados automaticamente). Para usar o SQL Server, altere esse valor para `false` e aplique as migrations abaixo. As ferramentas `dotnet ef` sempre utilizam SQL Server via `Data/AppDbContextFactory.cs`.

1. Ajuste a connection string `DefaultConnection` em `GestaoProdutosApi/appsettings.json` caso utilize uma instância diferente do SQL Server LocalDB:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GestaoProdutosDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```
2. Para criar ou atualizar o banco via EF Core CLI:
   ```bash
   dotnet ef migrations add InitialCreate --project GestaoProdutosApi --startup-project GestaoProdutosApi
   dotnet ef database update --project GestaoProdutosApi --startup-project GestaoProdutosApi
   ```
   *(Alternativamente, execute o script `database_script.sql` diretamente no SQL Server.)*

---

## Credenciais Padrão (Seed Inicial)

| Perfil | E-mail | Senha | Permissões |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@gestaoprodutos.com` | `Admin@123` | Acesso total (`GET`, `POST`, `PUT`, `DELETE`) |
| **User** | `user@gestaoprodutos.com` | `User@123` | Somente leitura (`GET`) |

---

## Tabela de Endpoints

| Recurso | Método | Rota | Acesso | Status Codes |
| :--- | :--- | :--- | :--- | :--- |
| Auth | `POST` | `/api/auth/register` | Público | `201`, `400`, `409` |
| Auth | `POST` | `/api/auth/login` | Público | `200`, `400`, `401` |
| Categorias | `GET` | `/api/categorias` | Autenticado (`Admin`/`User`) | `200`, `401` |
| Categorias | `GET` | `/api/categorias/{id}` | Autenticado (`Admin`/`User`) | `200`, `401`, `404` |
| Categorias | `POST` | `/api/categorias` | `Admin` | `201`, `400`, `401`, `403` |
| Categorias | `PUT` | `/api/categorias/{id}` | `Admin` | `200`, `400`, `401`, `403`, `404` |
| Categorias | `DELETE` | `/api/categorias/{id}` | `Admin` | `204`, `400`, `401`, `403`, `404` |
| Produtos | `GET` | `/api/produtos` | Autenticado (`Admin`/`User`) | `200`, `401` |
| Produtos | `GET` | `/api/produtos/{id}` | Autenticado (`Admin`/`User`) | `200`, `401`, `404` |
| Produtos | `POST` | `/api/produtos` | `Admin` | `201`, `400`, `401`, `403`, `404` |
| Produtos | `PUT` | `/api/produtos/{id}` | `Admin` | `200`, `400`, `401`, `403`, `404` |
| Produtos | `DELETE` | `/api/produtos/{id}` | `Admin` | `204`, `401`, `403`, `404` |

---

## Execução da Aplicação e Suíte de Testes

- **Executar a API + Interface Web:**
  ```bash
  dotnet run --project GestaoProdutosApi
  ```
  - Interface Web: http://localhost:5184/
  - Swagger UI (com suporte Bearer JWT): http://localhost:5184/swagger

- **Executar a Pirâmide de Testes — Opcional (Unitários, Integração e E2E):**
  ```bash
  dotnet test --logger "console;verbosity=detailed"
  ```
