# Documento de Arquitetura — GestaoProdutosApi

## 1. Visão Geral

O sistema **GestaoProdutosApi** foi estruturado seguindo o padrão de **Arquitetura em Camadas (Layered Architecture)** sobre **ASP.NET Core 8.0**, com separação estrita de responsabilidades entre apresentação/roteamento, contratos de dados, regras de negócio, acesso a dados e tratamento global de erros.

O objetivo dessa organização é garantir baixo acoplamento, facilidade de manutenção, testabilidade isolada e alinhamento completo entre o Back-End e a interface Web.

---

## 2. Estrutura de Camadas e Responsabilidades

```text
Cliente (Bootstrap 5 / Swagger / Postman)
   │
   ▼
[ Middlewares ]  ──► ExceptionHandlingMiddleware (padronização global de erros JSON)
   │
   ▼
[ Controllers ]  ──► AuthController, CategoriasController, ProdutosController
   │                 (roteamento, [Authorize]/[Authorize(Roles)], validação de DTOs, Status Codes)
   ▼
[ Services ]     ──► AuthService, CategoriaService, ProdutoService
   │                 (regras de negócio, hash PBKDF2, geração JWT, mapeamento Model <-> DTO)
   ▼
[ Repositories ] ──► UsuarioRepository, CategoriaRepository, ProdutoRepository
   │                 (isolamento do DbContext e queries assíncronas com EF Core)
   ▼
[ Data / Models ]──► AppDbContext (Fluent API + Seed) + Entidades e Validações Customizadas
   │
   ▼
SQL Server (via Migrations / database_script.sql)
```

### Detalhamento por Camada

1. **`Models/` (Domínio e Validações)**
   - Contém as entidades `Usuario`, `Categoria` e `Produto`.
   - Utiliza **Data Annotations** e atributos de validação customizados (`PrecoMaiorQueZeroAttribute` e `EstoqueNaoNegativoAttribute` em `Models/Validations/ProdutoValidations.cs`).

2. **`DTOs/` (Data Transfer Objects)**
   - Separa os contratos de entrada e saída da API (`RegisterRequestDto`, `LoginRequestDto`, `AuthResponseDto`, `CategoriaCreateDto`, `CategoriaUpdateDto`, `CategoriaResponseDto`, `ProdutoCreateDto`, `ProdutoUpdateDto`, `ProdutoResponseDto`, `ApiErrorResponse`).
   - Impede a exposição direta das entidades de banco (como `SenhaHash`) e evita *over-posting*.

3. **`Data/` (Persistência e Mapeamento)**
   - `AppDbContext` configura tabelas, tamanhos de coluna, índice único em `Usuario.Email`, precisão `decimal(18,2)` para `Produto.Preco` e relacionamento `1:N` entre `Categoria` e `Produto` com `DeleteBehavior.Restrict`.
   - Realiza o *seed* inicial de 1 usuário `Admin`, 1 usuário `User`, 3 categorias e 2 produtos.

4. **`Repositories/` (Acesso a Dados)**
   - Interfaces (`IUsuarioRepository`, `ICategoriaRepository`, `IProdutoRepository`) e implementações que encapsulam o `AppDbContext`, permitindo mockagem nos testes unitários.
   - Leituras de listagem utilizam `AsNoTracking()` para melhor desempenho.

5. **`Services/` (Regras de Negócio)**
   - `AuthService`: normaliza e-mails, valida unicidade, realiza hashing de senhas com **PBKDF2 (SHA-256, 100.000 iterações e salt aleatório)** via `PasswordHasher` e gera tokens JWT contendo `ClaimTypes.NameIdentifier`, `ClaimTypes.Name`, `ClaimTypes.Email` e `ClaimTypes.Role`.
   - `CategoriaService` e `ProdutoService`: validam existência de registros relacionados (ex.: impedir exclusão de categoria com produtos vinculados e impedir preço $\le 0$ ou estoque negativo) e realizam o mapeamento entre `Models` e `DTOs`.

6. **`Middlewares/` (Tratamento Global de Exceções)**
   - `ExceptionHandlingMiddleware` intercepta exceções não tratadas no pipeline e converte exceções de domínio (`NotFoundException`, `BusinessException`, `ConflictException`, `UnauthorizedException`) em respostas JSON padronizadas (`ApiErrorResponse`) com os códigos HTTP `404`, `400`, `409`, `401` e `500`.

7. **`Controllers/` (Camada de Entrada HTTP)**
   - Responsável exclusivamente por roteamento REST (`/api/auth`, `/api/categorias`, `/api/produtos`), aplicação de políticas de autenticação/autorização (`[Authorize]` para leitura e `[Authorize(Roles = "Admin")]` para escrita) e retorno dos Status Codes (`200`, `201`, `204`, `400`, `401`, `403`, `404`).

8. **`wwwroot/` (Front-End Integrado)**
   - Interface responsiva servida diretamente pela aplicação ASP.NET Core usando **HTML5, CSS3, Bootstrap 5 (CDN) e JavaScript puro (`fetch` API)**, consumindo os endpoints REST com envio automático do header `Authorization: Bearer <token>`.

---

## 3. Banco de Dados (Migrations e Script SQL)

- **Migrations EF Core:** localizadas em `GestaoProdutosApi/Migrations/` (`20261204010853_InitialCreate.cs` e `AppDbContextModelSnapshot.cs`).
- **Script SQL equivalente:** disponível na raiz do projeto em `database_script.sql`, gerado de forma idempotente via `dotnet ef migrations script --idempotent` contendo toda a criação de tabelas (`Usuarios`, `Categorias`, `Produtos`, `__EFMigrationsHistory`), índices, chaves estrangeiras e carga inicial (`INSERT`).
- **Provedor configurável:** a chave `UseInMemoryDatabase` alterna entre SQL Server (padrão em `appsettings.json`) e EF Core InMemory (ativo em `appsettings.Development.json` para execução local sem SQL Server). A classe `AppDbContextFactory` (`IDesignTimeDbContextFactory`) garante que o `dotnet ef` sempre gere/aplique migrations contra o SQL Server.
- **Padronização de erros de validação:** o `InvalidModelStateResponseFactory` retorna `400` no mesmo formato `ApiErrorResponse` utilizado pelo middleware global.

---

## 4. Segurança e Controle de Acesso (RBAC + JWT)

- **Autenticação Stateless** via `Microsoft.AspNetCore.Authentication.JwtBearer` validando emissor (`Issuer`), audiência (`Audience`), tempo de expiração (`ClockSkew = TimeSpan.Zero`) e assinatura HMAC-SHA256.
- **Autorização por Perfil:**
  - `User`: permissão de leitura (`GET` em `/api/produtos` e `/api/categorias`).
  - `Admin`: permissão total (`GET`, `POST`, `PUT`, `DELETE`).
- **Documentação Swagger:** configurada com esquema de segurança `Bearer` JWT para testes autenticados diretamente pelo navegador.

---

## 5. Suíte de Testes (Opcional)

De maneira **opcional** (não obrigatória ao escopo principal), foi incluído o projeto `GestaoProdutosApi.Tests` estruturado em 3 níveis da Pirâmide de Testes para maior segurança contra regressões:
- `UnitTests/`: validação isolada de `Services` e regras de negócio com `xUnit`, `Moq` e `FluentAssertions`.
- `IntegrationTests/`: testes reais do pipeline HTTP via `WebApplicationFactory<Program>` e banco em memória.
- `E2ETests/`: fluxo completo ponta a ponta e auditoria estática/funcional do contrato JSON entre `wwwroot/js/app.js` e a API.
