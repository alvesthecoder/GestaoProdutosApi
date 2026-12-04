using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Repositories;
using GestaoProdutosApi.Services;
using Microsoft.Extensions.Configuration;
using Moq;

namespace GestaoProdutosApi.Tests.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _usuarioRepoMock;
    private readonly IConfiguration _configuration;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _usuarioRepoMock = new Mock<IUsuarioRepository>();
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ChaveSecretaSuperSeguraParaTestesUnitarios2026!@#",
                ["Jwt:Issuer"] = "GestaoProdutosApi",
                ["Jwt:Audience"] = "GestaoProdutosApiClient",
                ["Jwt:ExpirationMinutes"] = "60"
            })
            .Build();

        _sut = new AuthService(_usuarioRepoMock.Object, _configuration);
    }

    [Fact]
    public void PasswordHasher_DeveGerarHashValidoEVerificarCorretamente()
    {
        string hash = PasswordHasher.Hash("SenhaForte@123");

        PasswordHasher.Verify("SenhaForte@123", hash).Should().BeTrue();
        PasswordHasher.Verify("SenhaErrada", hash).Should().BeFalse();
    }

    [Fact]
    public void GenerateJwtToken_DeveConterClaimsObrigatorias()
    {
        var usuario = new Usuario
        {
            Id = 42,
            Nome = "Maria Admin",
            Email = "maria@empresa.com",
            Role = "Admin"
        };

        var (token, expiraEm) = _sut.GenerateJwtToken(usuario);

        token.Should().NotBeNullOrWhiteSpace();
        expiraEm.Should().BeAfter(DateTime.UtcNow);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "42");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Name && c.Value == "Maria Admin");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "Admin");
    }

    [Fact]
    public async Task RegisterAsync_QuandoEmailJaExiste_DeveLancarConflictException()
    {
        _usuarioRepoMock.Setup(r => r.EmailExistsAsync("dup@empresa.com")).ReturnsAsync(true);

        var dto = new RegisterRequestDto
        {
            Nome = "Teste",
            Email = "dup@empresa.com",
            Senha = "Password@123",
            Role = "User"
        };

        Func<Task> act = () => _sut.RegisterAsync(dto);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task RegisterAsync_QuandoValido_DeveRetornarTokenEDadosUsuario()
    {
        _usuarioRepoMock.Setup(r => r.EmailExistsAsync("novo@empresa.com")).ReturnsAsync(false);
        _usuarioRepoMock.Setup(r => r.AddAsync(It.IsAny<Usuario>()))
            .ReturnsAsync((Usuario u) =>
            {
                u.Id = 10;
                return u;
            });

        var dto = new RegisterRequestDto
        {
            Nome = "Novo Usuário",
            Email = "novo@empresa.com",
            Senha = "Password@123",
            Role = "User"
        };

        var result = await _sut.RegisterAsync(dto);

        result.Token.Should().NotBeNullOrWhiteSpace();
        result.Email.Should().Be("novo@empresa.com");
        result.Role.Should().Be("User");
    }

    [Fact]
    public async Task LoginAsync_QuandoSenhaInvalida_DeveLancarUnauthorizedException()
    {
        var usuario = new Usuario
        {
            Id = 1,
            Nome = "Admin",
            Email = "admin@empresa.com",
            SenhaHash = PasswordHasher.Hash("Correta@123"),
            Role = "Admin"
        };
        _usuarioRepoMock.Setup(r => r.GetByEmailAsync("admin@empresa.com")).ReturnsAsync(usuario);

        Func<Task> act = () => _sut.LoginAsync(new LoginRequestDto
        {
            Email = "admin@empresa.com",
            Senha = "Errada"
        });

        await act.Should().ThrowAsync<UnauthorizedException>();
    }
}
