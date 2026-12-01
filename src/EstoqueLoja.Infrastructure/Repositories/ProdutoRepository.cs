using EstoqueLoja.Domain.Entities;
using EstoqueLoja.Domain.Interfaces;
using EstoqueLoja.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EstoqueLoja.Infrastructure.Repositories;

public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    public ProdutoRepository(AppDbContext context) : base(context) { }

    // Eager Loading: traz o nome da Categoria na mesma consulta (JOIN)
    public async Task<IEnumerable<Produto>> ObterTodosComCategoriaAsync()
    {
        return await _dbSet
            .Include(p => p.Categoria)
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ToListAsync();
    }

    public async Task<Produto?> ObterComCategoriaAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
