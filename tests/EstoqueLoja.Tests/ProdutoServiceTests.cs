using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Services;
using EstoqueLoja.Domain.Entities;
using EstoqueLoja.Domain.Exceptions;
using EstoqueLoja.Domain.Interfaces;
using Moq;

namespace EstoqueLoja.Tests;

public class ProdutoServiceTests
{
    private readonly Mock<IProdutoRepository> _produtoRepo = new();
    private readonly Mock<ICategoriaRepository> _categoriaRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly ProdutoService _service;

    public ProdutoServiceTests()
    {
        _categoriaRepo.Setup(r => r.ObterPorIdAsync(1))
                      .ReturnsAsync(new Categoria { Id = 1, Nome = "Bebidas" });
        _service = new ProdutoService(_produtoRepo.Object, _categoriaRepo.Object, _uow.Object);
    }

    [Fact]
    public async Task Criar_DeveSalvarProduto_QuandoDadosForemValidos()
    {
        var request = new ProdutoRequest { Nome = "Suco", Preco = 5.5m, Quantidade = 10, CategoriaId = 1 };

        var resposta = await _service.CriarAsync(request);

        Assert.Equal("Bebidas", resposta.CategoriaNome);
        _produtoRepo.Verify(r => r.AdicionarAsync(It.IsAny<Produto>()), Times.Once);
        _uow.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public async Task Criar_DeveLancarExcecao_QuandoPrecoNaoForPositivo(decimal preco)
    {
        var request = new ProdutoRequest { Nome = "Suco", Preco = preco, Quantidade = 1, CategoriaId = 1 };

        var ex = await Assert.ThrowsAsync<NegocioException>(() => _service.CriarAsync(request));

        Assert.Contains("preço", ex.Message);
        _uow.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task Criar_DeveLancarExcecao_QuandoQuantidadeForNegativa()
    {
        var request = new ProdutoRequest { Nome = "Suco", Preco = 5, Quantidade = -1, CategoriaId = 1 };

        await Assert.ThrowsAsync<NegocioException>(() => _service.CriarAsync(request));
        _uow.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task Criar_DeveLancarExcecao_QuandoCategoriaNaoExistir()
    {
        var request = new ProdutoRequest { Nome = "Suco", Preco = 5, Quantidade = 1, CategoriaId = 99 };

        await Assert.ThrowsAsync<NegocioException>(() => _service.CriarAsync(request));
    }

    [Fact]
    public async Task Atualizar_DeveLancarNaoEncontrado_QuandoProdutoNaoExistir()
    {
        var request = new ProdutoRequest { Nome = "Suco", Preco = 5, Quantidade = 1, CategoriaId = 1 };

        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.AtualizarAsync(42, request));
    }
}
