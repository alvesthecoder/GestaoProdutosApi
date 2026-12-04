using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Repositories;

namespace GestaoProdutosApi.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<CategoriaResponseDto>> GetAllAsync()
    {
        var categorias = await _categoriaRepository.GetAllAsync();
        return categorias.Select(MapToDto);
    }

    public async Task<CategoriaResponseDto> GetByIdAsync(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Categoria com ID {id} não encontrada.");

        return MapToDto(categoria);
    }

    public async Task<CategoriaResponseDto> CreateAsync(CategoriaCreateDto dto)
    {
        var categoria = new Categoria
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Ativo = dto.Ativo
        };

        var criada = await _categoriaRepository.AddAsync(categoria);
        return MapToDto(criada);
    }

    public async Task<CategoriaResponseDto> UpdateAsync(int id, CategoriaUpdateDto dto)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Categoria com ID {id} não encontrada.");

        categoria.Nome = dto.Nome.Trim();
        categoria.Descricao = dto.Descricao?.Trim();
        categoria.Ativo = dto.Ativo;

        await _categoriaRepository.UpdateAsync(categoria);
        return MapToDto(categoria);
    }

    public async Task DeleteAsync(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Categoria com ID {id} não encontrada.");

        if (await _categoriaRepository.HasProdutosAsync(id))
        {
            throw new BusinessException("Não é possível excluir uma categoria que possui produtos vinculados.");
        }

        await _categoriaRepository.DeleteAsync(categoria);
    }

    private static CategoriaResponseDto MapToDto(Categoria categoria)
    {
        return new CategoriaResponseDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Descricao = categoria.Descricao,
            Ativo = categoria.Ativo
        };
    }
}
