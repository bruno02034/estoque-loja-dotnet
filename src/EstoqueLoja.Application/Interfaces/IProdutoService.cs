using EstoqueLoja.Application.DTOs;

namespace EstoqueLoja.Application.Interfaces;

public interface IProdutoService
{
    Task<IEnumerable<ProdutoResponse>> ListarAsync();
    Task<ProdutoResponse?> ObterPorIdAsync(int id);
    Task<ProdutoResponse> CriarAsync(ProdutoRequest request);
    Task AtualizarAsync(int id, ProdutoRequest request);
    Task RemoverAsync(int id);
}
