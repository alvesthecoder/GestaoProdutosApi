using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using GestaoProdutosApi.DTOs;

namespace GestaoProdutosApi.Tests.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> LoginAndGetTokenAsync(string email, string senha)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = email,
            Senha = senha
        });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        auth.Should().NotBeNull();
        return auth!.Token;
    }

    [Fact]
    public async Task EndpointsProtegidos_SemToken_DevemRetornar401Unauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;

        var resProdutos = await _client.GetAsync("/api/produtos");
        var resCategorias = await _client.GetAsync("/api/categorias");

        resProdutos.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        resCategorias.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task UsuarioComum_PodeLer_MasRecebe403AoCriarEditarOuExcluir()
    {
        string token = await LoginAndGetTokenAsync("user@gestaoprodutos.com", "User@123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var getRes = await _client.GetAsync("/api/produtos");
        getRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var postRes = await _client.PostAsJsonAsync("/api/produtos", new ProdutoCreateDto
        {
            Nome = "Teste Bloqueado",
            Preco = 100m,
            QuantidadeEstoque = 5,
            CategoriaId = 1
        });
        postRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var putRes = await _client.PutAsJsonAsync("/api/produtos/1", new ProdutoUpdateDto
        {
            Nome = "Teste Bloqueado",
            Preco = 100m,
            QuantidadeEstoque = 5,
            CategoriaId = 1
        });
        putRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var deleteRes = await _client.DeleteAsync("/api/produtos/1");
        deleteRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_CrudCompletoProdutos_E_ValidacoesStatusCodes()
    {
        string token = await LoginAndGetTokenAsync("admin@gestaoprodutos.com", "Admin@123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var invalidRes = await _client.PostAsJsonAsync("/api/produtos", new ProdutoCreateDto
        {
            Nome = "Inválido",
            Preco = 0m,
            QuantidadeEstoque = -2,
            CategoriaId = 1
        });
        invalidRes.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var notFoundRes = await _client.GetAsync("/api/produtos/99999");
        notFoundRes.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var createRes = await _client.PostAsJsonAsync("/api/produtos", new ProdutoCreateDto
        {
            Nome = "Monitor Ultrawide",
            Descricao = "34 polegadas",
            Preco = 2599.90m,
            QuantidadeEstoque = 8,
            CategoriaId = 2
        });
        createRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var criado = await createRes.Content.ReadFromJsonAsync<ProdutoResponseDto>();
        criado.Should().NotBeNull();
        criado!.Id.Should().BeGreaterThan(0);

        var updateRes = await _client.PutAsJsonAsync($"/api/produtos/{criado.Id}", new ProdutoUpdateDto
        {
            Nome = "Monitor Ultrawide Pro",
            Descricao = "34 polegadas 144Hz",
            Preco = 2899.90m,
            QuantidadeEstoque = 10,
            CategoriaId = 2
        });
        updateRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteRes = await _client.DeleteAsync($"/api/produtos/{criado.Id}");
        deleteRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Admin_AtualizarProdutoTrocandoCategoria_DeveRetornarCategoriaNomeAtualizado()
    {
        string token = await LoginAndGetTokenAsync("admin@gestaoprodutos.com", "Admin@123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createRes = await _client.PostAsJsonAsync("/api/produtos", new ProdutoCreateDto
        {
            Nome = "Cadeira Ergonômica",
            Preco = 1200m,
            QuantidadeEstoque = 3,
            CategoriaId = 1
        });
        var criado = await createRes.Content.ReadFromJsonAsync<ProdutoResponseDto>();
        criado!.CategoriaNome.Should().Be("Eletrônicos");

        var updateRes = await _client.PutAsJsonAsync($"/api/produtos/{criado.Id}", new ProdutoUpdateDto
        {
            Nome = "Cadeira Ergonômica",
            Preco = 1200m,
            QuantidadeEstoque = 3,
            CategoriaId = 3
        });
        updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var atualizado = await updateRes.Content.ReadFromJsonAsync<ProdutoResponseDto>();
        atualizado!.CategoriaId.Should().Be(3);
        atualizado.CategoriaNome.Should().Be("Escritório");
    }

    [Fact]
    public async Task PayloadInvalido_DeveRetornar400NoFormatoApiErrorResponse()
    {
        string token = await LoginAndGetTokenAsync("admin@gestaoprodutos.com", "Admin@123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.PostAsJsonAsync("/api/categorias", new CategoriaCreateDto { Nome = "" });
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
        doc.RootElement.GetProperty("statusCode").GetInt32().Should().Be(400);
        doc.RootElement.GetProperty("message").GetString().Should().NotBeNullOrWhiteSpace();
        doc.RootElement.GetProperty("errors").GetArrayLength().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Admin_CategoriaInativa_DevePersistirAtivoFalse()
    {
        string token = await LoginAndGetTokenAsync("admin@gestaoprodutos.com", "Admin@123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await _client.PostAsJsonAsync("/api/categorias", new CategoriaCreateDto
        {
            Nome = "Categoria Inativa",
            Ativo = false
        });
        res.StatusCode.Should().Be(HttpStatusCode.Created);
        var criada = await res.Content.ReadFromJsonAsync<CategoriaResponseDto>();

        var get = await _client.GetFromJsonAsync<CategoriaResponseDto>($"/api/categorias/{criada!.Id}");
        get!.Ativo.Should().BeFalse();
    }

    [Fact]
    public async Task SwaggerJson_DeveSerGeradoSemErros_E_ConterBearerSecurity()
    {
        var response = await _client.GetAsync("/swagger/v1/swagger.json");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        string json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        root.GetProperty("paths").TryGetProperty("/api/auth/login", out _).Should().BeTrue();
        root.GetProperty("paths").TryGetProperty("/api/produtos", out _).Should().BeTrue();
        root.GetProperty("paths").TryGetProperty("/api/categorias", out _).Should().BeTrue();
        root.GetProperty("components").GetProperty("securitySchemes").TryGetProperty("Bearer", out _).Should().BeTrue();
    }
}
