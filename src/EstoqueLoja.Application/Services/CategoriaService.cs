using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Domain.Entities;
using EstoqueLoja.Domain.Exceptions;
using EstoqueLoja.Domain.Interfaces;

namespace EstoqueLoja.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IUnitOfWork _uow;

    public CategoriaService(ICategoriaRepository categoriaRepository, IUnitOfWork uow)
    {
        _categoriaRepository = categoriaRepository;
        _uow = uow;
    }

    public async Task<IEnumerable<CategoriaResponse>> ListarAsync()
    {
        var categorias = await _categoriaRepository.ObterTodasComProdutosAsync();
        return categorias.Select(c => new CategoriaResponse
        {
            Id = c.Id,
            Nome = c.Nome,
            Descricao = c.Descricao,
            DataCadastro = c.DataCadastro,
            QuantidadeProdutos = c.Produtos.Count
        });
    }

    public async Task<CategoriaResponse?> ObterPorIdAsync(int id)
    {
        var categoria = await _categoriaRepository.ObterComProdutosAsync(id);
        return categoria == null ? null : ParaResponse(categoria);
    }

    public async Task<CategoriaResponse> CriarAsync(CategoriaRequest request)
    {
        await ValidarAsync(request, 0);

        var categoria = new Categoria
        {
            Nome = request.Nome.Trim(),
            Descricao = request.Descricao?.Trim(),
            DataCadastro = DateTime.UtcNow
        };

        await _categoriaRepository.AdicionarAsync(categoria);
        await _uow.CommitAsync();
        return ParaResponse(categoria);
    }

    public async Task AtualizarAsync(int id, CategoriaRequest request)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Categoria {id} não encontrada.");

        await ValidarAsync(request, id);

        categoria.Nome = request.Nome.Trim();
        categoria.Descricao = request.Descricao?.Trim();

        _categoriaRepository.Atualizar(categoria);
        await _uow.CommitAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Categoria {id} não encontrada.");

        // REGRA DE NEGÓCIO 1: não excluir categoria que possui produtos vinculados
        if (await _categoriaRepository.PossuiProdutosAsync(id))
            throw new NegocioException("Não é possível excluir esta categoria, pois existem produtos vinculados a ela.");

        _categoriaRepository.Remover(categoria);
        await _uow.CommitAsync();
    }

    private async Task ValidarAsync(CategoriaRequest request, int idAtual)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new NegocioException("O nome da categoria é obrigatório.");

        // REGRA DE NEGÓCIO 2: não permitir duas categorias com o mesmo nome
        if (await _categoriaRepository.ExisteComNomeAsync(request.Nome, idAtual))
            throw new NegocioException($"Já existe uma categoria com o nome \"{request.Nome.Trim()}\".");
    }

    private static CategoriaResponse ParaResponse(Categoria c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Descricao = c.Descricao,
        DataCadastro = c.DataCadastro,
        QuantidadeProdutos = c.Produtos.Count
    };
}
