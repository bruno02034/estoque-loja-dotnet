using EstoqueLoja.Domain.Entities;

namespace EstoqueLoja.Domain.Interfaces;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<IEnumerable<Produto>> ObterTodosComCategoriaAsync();
    Task<Produto?> ObterComCategoriaAsync(int id);
}
