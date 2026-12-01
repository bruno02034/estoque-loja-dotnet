using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Services;
using EstoqueLoja.Domain.Entities;
using EstoqueLoja.Domain.Exceptions;
using EstoqueLoja.Domain.Interfaces;
using Moq;

namespace EstoqueLoja.Tests;

public class CategoriaServiceTests
{
    private readonly Mock<ICategoriaRepository> _categoriaRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly CategoriaService _service;

    public CategoriaServiceTests()
    {
        _service = new CategoriaService(_categoriaRepo.Object, _uow.Object);
    }

    [Fact]
    public async Task Remover_DeveLancarExcecao_QuandoCategoriaPossuirProdutos()
    {
        var categoria = new Categoria { Id = 1, Nome = "Bebidas" };
        _categoriaRepo.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(categoria);
        _categoriaRepo.Setup(r => r.PossuiProdutosAsync(1)).ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<NegocioException>(() => _service.RemoverAsync(1));

        Assert.Contains("produtos vinculados", ex.Message);
        _categoriaRepo.Verify(r => r.Remover(It.IsAny<Categoria>()), Times.Never);
        _uow.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task Remover_DeveExcluir_QuandoCategoriaNaoPossuirProdutos()
    {
        var categoria = new Categoria { Id = 2, Nome = "Limpeza" };
        _categoriaRepo.Setup(r => r.ObterPorIdAsync(2)).ReturnsAsync(categoria);
        _categoriaRepo.Setup(r => r.PossuiProdutosAsync(2)).ReturnsAsync(false);

        await _service.RemoverAsync(2);

        _categoriaRepo.Verify(r => r.Remover(categoria), Times.Once);
        _uow.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task Criar_DeveLancarExcecao_QuandoNomeJaExistir()
    {
        _categoriaRepo.Setup(r => r.ExisteComNomeAsync("Bebidas", 0)).ReturnsAsync(true);

        await Assert.ThrowsAsync<NegocioException>(
            () => _service.CriarAsync(new CategoriaRequest { Nome = "Bebidas" }));
        _uow.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task Remover_DeveLancarNaoEncontrado_QuandoCategoriaNaoExistir()
    {
        await Assert.ThrowsAsync<NaoEncontradoException>(() => _service.RemoverAsync(99));
    }
}
