using GestaoProdutosApi.DTOs;
using GestaoProdutosApi.Models;
using GestaoProdutosApi.Repositories;

namespace GestaoProdutosApi.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProdutoService(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository)
    {
        _produtoRepository = produtoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<ProdutoResponseDto>> GetAllAsync()
    {
        var produtos = await _produtoRepository.GetAllAsync();
        return produtos.Select(MapToDto);
    }

    public async Task<ProdutoResponseDto> GetByIdAsync(int id)
    {
        var produto = await _produtoRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Produto com ID {id} não encontrado.");

        return MapToDto(produto);
    }

    public async Task<ProdutoResponseDto> CreateAsync(ProdutoCreateDto dto)
    {
        ValidarRegrasProduto(dto.Preco, dto.QuantidadeEstoque);

        if (!await _categoriaRepository.ExistsAsync(dto.CategoriaId))
        {
            throw new NotFoundException($"Categoria com ID {dto.CategoriaId} não encontrada.");
        }

        var produto = new Produto
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Preco = dto.Preco,
            QuantidadeEstoque = dto.QuantidadeEstoque,
            CategoriaId = dto.CategoriaId,
            DataCadastro = DateTime.UtcNow
        };

        var criado = await _produtoRepository.AddAsync(produto);
        return MapToDto(criado);
    }

    public async Task<ProdutoResponseDto> UpdateAsync(int id, ProdutoUpdateDto dto)
    {
        ValidarRegrasProduto(dto.Preco, dto.QuantidadeEstoque);

        var produto = await _produtoRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Produto com ID {id} não encontrado.");

        var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaId)
            ?? throw new NotFoundException($"Categoria com ID {dto.CategoriaId} não encontrada.");

        produto.Nome = dto.Nome.Trim();
        produto.Descricao = dto.Descricao?.Trim();
        produto.Preco = dto.Preco;
        produto.QuantidadeEstoque = dto.QuantidadeEstoque;
        // FK e navegação atualizadas juntas para evitar 'categoriaNome' desatualizado após troca de categoria.
        produto.CategoriaId = categoria.Id;
        produto.Categoria = categoria;

        await _produtoRepository.UpdateAsync(produto);
        return MapToDto(produto);
    }

    public async Task DeleteAsync(int id)
    {
        var produto = await _produtoRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Produto com ID {id} não encontrado.");

        await _produtoRepository.DeleteAsync(produto);
    }

    private static void ValidarRegrasProduto(decimal preco, int quantidadeEstoque)
    {
        if (preco <= 0)
        {
            throw new BusinessException("O preço do produto deve ser maior que zero.");
        }

        if (quantidadeEstoque < 0)
        {
            throw new BusinessException("A quantidade em estoque não pode ser negativa.");
        }
    }

    private static ProdutoResponseDto MapToDto(Produto produto)
    {
        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            QuantidadeEstoque = produto.QuantidadeEstoque,
            DataCadastro = produto.DataCadastro,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome ?? string.Empty
        };
    }
}
