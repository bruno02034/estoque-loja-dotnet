using EstoqueLoja.Domain.Entities;
using EstoqueLoja.Domain.Interfaces;
using EstoqueLoja.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EstoqueLoja.Infrastructure.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Categoria>> ObterTodasComProdutosAsync()
    {
        return await _dbSet
            .Include(c => c.Produtos)
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Categoria?> ObterComProdutosAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Produtos)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExisteComNomeAsync(string nome, int idIgnorado = 0)
    {
        var nomeNormalizado = nome.Trim().ToLower();
        return await _dbSet.AnyAsync(c => c.Id != idIgnorado && c.Nome.ToLower() == nomeNormalizado);
    }

    public async Task<bool> PossuiProdutosAsync(int categoriaId)
    {
        return await _context.Produtos.AnyAsync(p => p.CategoriaId == categoriaId);
    }
}
