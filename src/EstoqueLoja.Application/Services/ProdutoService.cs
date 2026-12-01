using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Domain.Entities;
using EstoqueLoja.Domain.Exceptions;
using EstoqueLoja.Domain.Interfaces;

namespace EstoqueLoja.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IUnitOfWork _uow;

    public ProdutoService(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository, IUnitOfWork uow)
    {
        _produtoRepository = produtoRepository;
        _categoriaRepository = categoriaRepository;
        _uow = uow;
    }

    public async Task<IEnumerable<ProdutoResponse>> ListarAsync()
    {
        var produtos = await _produtoRepository.ObterTodosComCategoriaAsync();
        return produtos.Select(ParaResponse);
    }

    public async Task<ProdutoResponse?> ObterPorIdAsync(int id)
    {
        var produto = await _produtoRepository.ObterComCategoriaAsync(id);
        return produto == null ? null : ParaResponse(produto);
    }

    public async Task<ProdutoResponse> CriarAsync(ProdutoRequest request)
    {
        var categoria = await ValidarAsync(request);

        var produto = new Produto
        {
            Nome = request.Nome.Trim(),
            Preco = request.Preco,
            Quantidade = request.Quantidade,
            CategoriaId = request.CategoriaId
        };

        await _produtoRepository.AdicionarAsync(produto);
        await _uow.CommitAsync();

        produto.Categoria = categoria;
        return ParaResponse(produto);
    }

    public async Task AtualizarAsync(int id, ProdutoRequest request)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Produto {id} não encontrado.");

        await ValidarAsync(request);

        produto.Nome = request.Nome.Trim();
        produto.Preco = request.Preco;
        produto.Quantidade = request.Quantidade;
        produto.CategoriaId = request.CategoriaId;

        _produtoRepository.Atualizar(produto);
        await _uow.CommitAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Produto {id} não encontrado.");

        _produtoRepository.Remover(produto);
        await _uow.CommitAsync();
    }

    // Regras de negócio validadas antes de chamar o repositório
    private async Task<Categoria> ValidarAsync(ProdutoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nome))
            throw new NegocioException("O nome do produto é obrigatório.");

        // REGRA DE NEGÓCIO 3: preço deve ser maior que zero
        if (request.Preco <= 0)
            throw new NegocioException("O preço do produto deve ser maior que zero.");

        // REGRA DE NEGÓCIO 4: quantidade em estoque não pode ser negativa
        if (request.Quantidade < 0)
            throw new NegocioException("A quantidade em estoque não pode ser negativa.");

        // REGRA DE NEGÓCIO 5: o produto deve pertencer a uma categoria existente
        var categoria = await _categoriaRepository.ObterPorIdAsync(request.CategoriaId);
        if (categoria == null)
            throw new NegocioException($"A categoria informada (Id {request.CategoriaId}) não existe.");

        return categoria;
    }

    private static ProdutoResponse ParaResponse(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Preco = p.Preco,
        Quantidade = p.Quantidade,
        CategoriaId = p.CategoriaId,
        CategoriaNome = p.Categoria?.Nome ?? string.Empty
    };
}
