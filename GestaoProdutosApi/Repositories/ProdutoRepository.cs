using GestaoProdutosApi.Data;
using GestaoProdutosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoProdutosApi.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Produto>> GetAllAsync()
    {
        return await _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Produto?> GetByIdAsync(int id)
    {
        return await _context.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Produto> AddAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        await _context.Entry(produto).Reference(p => p.Categoria).LoadAsync();
        return produto;
    }

    public async Task UpdateAsync(Produto produto)
    {
        // Update() em entidade já rastreada marcaria o grafo inteiro (incluindo Categoria) como Modified.
        if (_context.Entry(produto).State == EntityState.Detached)
        {
            _context.Produtos.Update(produto);
        }

        await _context.SaveChangesAsync();

        if (produto.Categoria is null)
        {
            await _context.Entry(produto).Reference(p => p.Categoria).LoadAsync();
        }
    }

    public async Task DeleteAsync(Produto produto)
    {
        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
    }
}
