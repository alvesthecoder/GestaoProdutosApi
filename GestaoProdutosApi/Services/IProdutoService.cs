using GestaoProdutosApi.DTOs;

namespace GestaoProdutosApi.Services;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoResponseDto>> GetAllAsync();
    Task<ProdutoResponseDto> GetByIdAsync(int id);
    Task<ProdutoResponseDto> CreateAsync(ProdutoCreateDto dto);
    Task<ProdutoResponseDto> UpdateAsync(int id, ProdutoUpdateDto dto);
    Task DeleteAsync(int id);
}
