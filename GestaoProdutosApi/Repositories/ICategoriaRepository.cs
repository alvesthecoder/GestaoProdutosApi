using GestaoProdutosApi.Models;

namespace GestaoProdutosApi.Repositories;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> GetAllAsync();
    Task<Categoria?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasProdutosAsync(int id);
    Task<Categoria> AddAsync(Categoria categoria);
    Task UpdateAsync(Categoria categoria);
    Task DeleteAsync(Categoria categoria);
}
