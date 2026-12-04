using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;

namespace GestaoProdutosApi.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    (string Token, DateTime ExpiraEm) GenerateJwtToken(Usuario usuario);
}
