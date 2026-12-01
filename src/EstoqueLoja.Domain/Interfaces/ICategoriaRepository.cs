using EstoqueLoja.Domain.Entities;

namespace EstoqueLoja.Domain.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<IEnumerable<Categoria>> ObterTodasComProdutosAsync();
    Task<Categoria?> ObterComProdutosAsync(int id);
    Task<bool> ExisteComNomeAsync(string nome, int idIgnorado = 0);
    Task<bool> PossuiProdutosAsync(int categoriaId);
}
