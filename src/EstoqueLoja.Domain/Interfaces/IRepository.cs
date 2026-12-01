namespace EstoqueLoja.Domain.Interfaces;

// Repositório genérico com as operações básicas de CRUD.
public interface IRepository<T> where T : class
{
    Task<T?> ObterPorIdAsync(int id);
    Task<IEnumerable<T>> ObterTodosAsync();
    Task AdicionarAsync(T entidade);
    void Atualizar(T entidade);
    void Remover(T entidade);
}
