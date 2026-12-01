using EstoqueLoja.Domain.Interfaces;
using EstoqueLoja.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EstoqueLoja.Infrastructure.Repositories;

// Implementação genérica do Repository Pattern com EF Core.
// O SaveChanges fica a cargo do UnitOfWork.
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> ObterPorIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> ObterTodosAsync() => await _dbSet.AsNoTracking().ToListAsync();

    public async Task AdicionarAsync(T entidade) => await _dbSet.AddAsync(entidade);

    public void Atualizar(T entidade) => _dbSet.Update(entidade);

    public void Remover(T entidade) => _dbSet.Remove(entidade);
}
