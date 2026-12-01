using EstoqueLoja.Application.DTOs;

namespace EstoqueLoja.Application.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<CategoriaResponse>> ListarAsync();
    Task<CategoriaResponse?> ObterPorIdAsync(int id);
    Task<CategoriaResponse> CriarAsync(CategoriaRequest request);
    Task AtualizarAsync(int id, CategoriaRequest request);
    Task RemoverAsync(int id);
}
