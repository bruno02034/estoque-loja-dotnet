using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Domain.Exceptions;
using EstoqueLoja.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EstoqueLoja.Web.Controllers;

// CRUD da Entidade Filha (Produto) com Views Razor
public class ProdutosController : Controller
{
    private readonly IProdutoService _produtoService;
    private readonly ICategoriaService _categoriaService;

    public ProdutosController(IProdutoService produtoService, ICategoriaService categoriaService)
    {
        _produtoService = produtoService;
        _categoriaService = categoriaService;
    }

    // GET: /Produtos  (lista com o nome da Categoria, carregado via .Include())
    public async Task<IActionResult> Index()
    {
        var produtos = await _produtoService.ListarAsync();
        return View(produtos.Select(ParaViewModel));
    }

    // GET: /Produtos/Criar
    public async Task<IActionResult> Criar()
    {
        var model = new ProdutoViewModel();
        await CarregarCategoriasAsync(model);
        return View(model);
    }

    // POST: /Produtos/Criar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(ProdutoViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _produtoService.CriarAsync(ParaRequest(model));
                TempData["Sucesso"] = "Produto cadastrado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarCategoriasAsync(model);
        return View(model);
    }

    // GET: /Produtos/Editar/5
    public async Task<IActionResult> Editar(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound();

        var model = ParaViewModel(produto);
        await CarregarCategoriasAsync(model);
        return View(model);
    }

    // POST: /Produtos/Editar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ProdutoViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                await _produtoService.AtualizarAsync(id, ParaRequest(model));
                TempData["Sucesso"] = "Produto atualizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (NaoEncontradoException)
            {
                return NotFound();
            }
            catch (NegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarCategoriasAsync(model);
        return View(model);
    }

    // GET: /Produtos/Excluir/5 (tela de confirmação)
    public async Task<IActionResult> Excluir(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound();
        return View(ParaViewModel(produto));
    }

    // POST: /Produtos/Excluir/5
    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        try
        {
            await _produtoService.RemoverAsync(id);
            TempData["Sucesso"] = "Produto excluído com sucesso.";
        }
        catch (NaoEncontradoException)
        {
            return NotFound();
        }
        return RedirectToAction(nameof(Index));
    }

    // Monta o SelectList usado no <select> de categorias
    private async Task CarregarCategoriasAsync(ProdutoViewModel model)
    {
        var categorias = await _categoriaService.ListarAsync();
        model.Categorias = new SelectList(categorias, "Id", "Nome", model.CategoriaId);
    }

    private static ProdutoViewModel ParaViewModel(ProdutoResponse p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Preco = p.Preco,
        Quantidade = p.Quantidade,
        CategoriaId = p.CategoriaId,
        CategoriaNome = p.CategoriaNome
    };

    private static ProdutoRequest ParaRequest(ProdutoViewModel vm) => new()
    {
        Nome = vm.Nome,
        Preco = vm.Preco ?? 0,
        Quantidade = vm.Quantidade ?? 0,
        CategoriaId = vm.CategoriaId ?? 0
    };
}
