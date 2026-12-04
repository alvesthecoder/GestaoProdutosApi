using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Tests.IntegrationTests;

namespace GestaoProdutosApi.Tests.E2ETests;

public class FullJourneyAndContractTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public FullJourneyAndContractTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task JornadaCompletaUsuario_RegistroLoginCategoriaProdutoEdicaoExclusao()
    {
        string email = $"e2e_{Guid.NewGuid():N}@teste.com";

        var registerRes = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
        {
            Nome = "Engenheiro E2E",
            Email = email,
            Senha = "Password@123",
            Role = "Admin"
        });
        registerRes.StatusCode.Should().Be(HttpStatusCode.Created);

        var loginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = email,
            Senha = "Password@123"
        });
        loginRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginRes.Content.ReadFromJsonAsync<AuthResponseDto>();
        auth.Should().NotBeNull();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var catRes = await _client.PostAsJsonAsync("/api/categorias", new CategoriaCreateDto
        {
            Nome = "Categoria E2E",
            Descricao = "Criada no teste ponta a ponta",
            Ativo = true
        });
        catRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var categoria = await catRes.Content.ReadFromJsonAsync<CategoriaResponseDto>();
        categoria.Should().NotBeNull();

        var prodRes = await _client.PostAsJsonAsync("/api/produtos", new ProdutoCreateDto
        {
            Nome = "Produto E2E",
            Descricao = "Item inicial",
            Preco = 499.90m,
            QuantidadeEstoque = 15,
            CategoriaId = categoria!.Id
        });
        prodRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var produto = await prodRes.Content.ReadFromJsonAsync<ProdutoResponseDto>();
        produto.Should().NotBeNull();

        var listRes = await _client.GetAsync("/api/produtos");
        listRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var lista = await listRes.Content.ReadFromJsonAsync<List<ProdutoResponseDto>>();
        lista.Should().Contain(p => p.Id == produto!.Id && p.CategoriaNome == "Categoria E2E");

        var editRes = await _client.PutAsJsonAsync($"/api/produtos/{produto!.Id}", new ProdutoUpdateDto
        {
            Nome = "Produto E2E Atualizado",
            Descricao = "Item editado",
            Preco = 599.90m,
            QuantidadeEstoque = 25,
            CategoriaId = categoria.Id
        });
        editRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var editado = await editRes.Content.ReadFromJsonAsync<ProdutoResponseDto>();
        editado!.Nome.Should().Be("Produto E2E Atualizado");
        editado.Preco.Should().Be(599.90m);

        var delProdRes = await _client.DeleteAsync($"/api/produtos/{produto.Id}");
        delProdRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var delCatRes = await _client.DeleteAsync($"/api/categorias/{categoria.Id}");
        delCatRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getDeleted = await _client.GetAsync($"/api/produtos/{produto.Id}");
        getDeleted.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AuditoriaContrato_FrontEndJs_DeveEstarSincronizadoComApi()
    {
        string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        string jsPath = Path.Combine(repoRoot, "GestaoProdutosApi", "wwwroot", "js", "app.js");
        string htmlPath = Path.Combine(repoRoot, "GestaoProdutosApi", "wwwroot", "index.html");

        File.Exists(jsPath).Should().BeTrue();
        File.Exists(htmlPath).Should().BeTrue();

        string jsContent = await File.ReadAllTextAsync(jsPath);
        string htmlContent = await File.ReadAllTextAsync(htmlPath);

        jsContent.Should().Contain("const API_BASE_URL = \"/api\"");
        jsContent.Should().Contain("\"/auth/login\"");
        jsContent.Should().Contain("\"/auth/register\"");
        jsContent.Should().Contain("\"/categorias\"");
        jsContent.Should().Contain("\"/produtos\"");
        jsContent.Should().Contain("`Bearer ${token}`");
        htmlContent.Should().Contain("bootstrap@5.3.3");

        var loginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "admin@gestaoprodutos.com",
            Senha = "Admin@123"
        });
        string authJson = await loginRes.Content.ReadAsStringAsync();
        using var authDoc = JsonDocument.Parse(authJson);
        authDoc.RootElement.TryGetProperty("token", out var tokenProp).Should().BeTrue();
        authDoc.RootElement.TryGetProperty("nome", out _).Should().BeTrue();
        authDoc.RootElement.TryGetProperty("email", out _).Should().BeTrue();
        authDoc.RootElement.TryGetProperty("role", out _).Should().BeTrue();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenProp.GetString());
        var prodJson = await _client.GetStringAsync("/api/produtos");
        using var prodDoc = JsonDocument.Parse(prodJson);
        var firstProd = prodDoc.RootElement.EnumerateArray().First();

        string[] camposEsperadosPeloFront = { "id", "nome", "descricao", "preco", "quantidadeEstoque", "categoriaId", "categoriaNome" };
        foreach (string campo in camposEsperadosPeloFront)
        {
            firstProd.TryGetProperty(campo, out _).Should().BeTrue($"o front-end consome '{campo}' em camelCase");
            jsContent.Should().Contain(campo);
        }
    }
}
