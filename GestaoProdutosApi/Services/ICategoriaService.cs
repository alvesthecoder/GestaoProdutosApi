using GestaoProdutosApi.DTOs;

namespace GestaoProdutosApi.Services;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponseDto>> GetAllAsync();
    Task<CategoriaResponseDto> GetByIdAsync(int id);
    Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto);
    Task<CategoriaResponseDto> UpdateAsync(int id, CategoriaUpdateDto dto);
    Task DeleteAsync(int id);
}
