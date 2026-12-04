using GestaoProdutosApi.Models;

namespace GestaoProdutosApi.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario?> GetByIdAsync(int id);
    Task<bool> EmailExistsAsync(string email);
    Task<Usuario> AddAsync(Usuario usuario);
}
