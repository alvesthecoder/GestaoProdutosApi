using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GestaoProdutosApi.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        string emailNormalizado = dto.Email.Trim().ToLowerInvariant();

        if (await _usuarioRepository.EmailExistsAsync(emailNormalizado))
        {
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");
        }

        string role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role.Trim();
        if (role != "Admin" && role != "User")
        {
            throw new BusinessException("A role deve ser 'Admin' ou 'User'.");
        }

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = emailNormalizado,
            SenhaHash = PasswordHasher.Hash(dto.Senha),
            Role = role,
            DataCriacao = DateTime.UtcNow
        };

        var criado = await _usuarioRepository.AddAsync(usuario);
        var (token, expiraEm) = GenerateJwtToken(criado);

        return new AuthResponseDto
        {
            Token = token,
            Nome = criado.Nome,
            Email = criado.Email,
            Role = criado.Role,
            ExpiraEm = expiraEm
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        string emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.GetByEmailAsync(emailNormalizado);

        if (usuario is null || !PasswordHasher.Verify(dto.Senha, usuario.SenhaHash))
        {
            throw new UnauthorizedException("E-mail ou senha inválidos.");
        }

        var (token, expiraEm) = GenerateJwtToken(usuario);

        return new AuthResponseDto
        {
            Token = token,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Role = usuario.Role,
            ExpiraEm = expiraEm
        };
    }

    public (string Token, DateTime ExpiraEm) GenerateJwtToken(Usuario usuario)
    {
        string secretKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Configuração 'Jwt:Key' não encontrada.");
        string issuer = _configuration["Jwt:Issuer"] ?? "GestaoProdutosApi";
        string audience = _configuration["Jwt:Audience"] ?? "GestaoProdutosApiClient";
        int expirationMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out int mins) ? mins : 120;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        DateTime expiraEm = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.Role)
        };

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiraEm,
            signingCredentials: credentials
        );

        string token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        return (token, expiraEm);
    }
}
