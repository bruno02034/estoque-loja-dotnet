using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Domain.Exceptions;
using EstoqueLoja.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueLoja.Web.Controllers;

// CRUD da Entidade Pai (Categoria) com Views Razor
public class CategoriasController : Controller
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    // GET: /Categorias
    public async Task<IActionResult> Index()
    {
        var categorias = await _categoriaService.ListarAsync();
        return View(categorias.Select(ParaViewModel));
    }

    // GET: /Categorias/Criar
    public IActionResult Criar() => View(new CategoriaViewModel());

    // POST: /Categorias/Criar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CategoriaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _categoriaService.CriarAsync(ParaRequest(model));
            TempData["Sucesso"] = "Categoria cadastrada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (NegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Categorias/Editar/5
    public async Task<IActionResult> Editar(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        if (categoria == null) return NotFound();
        return View(ParaViewModel(categoria));
    }

    // POST: /Categorias/Editar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, CategoriaViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _categoriaService.AtualizarAsync(id, ParaRequest(model));
            TempData["Sucesso"] = "Categoria atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (NaoEncontradoException)
        {
            return NotFound();
        }
        catch (NegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: /Categorias/Excluir/5 (tela de confirmação)
    public async Task<IActionResult> Excluir(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        if (categoria == null) return NotFound();
        return View(ParaViewModel(categoria));
    }

    // POST: /Categorias/Excluir/5
    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        try
        {
            await _categoriaService.RemoverAsync(id);
            TempData["Sucesso"] = "Categoria excluída com sucesso.";
        }
        catch (NaoEncontradoException)
        {
            return NotFound();
        }
        catch (NegocioException ex)
        {
            // Regra: não excluir categoria com produtos vinculados
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private static CategoriaViewModel ParaViewModel(CategoriaResponse c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Descricao = c.Descricao,
        DataCadastro = c.DataCadastro,
        QuantidadeProdutos = c.QuantidadeProdutos
    };

    private static CategoriaRequest ParaRequest(CategoriaViewModel vm) => new()
    {
        Nome = vm.Nome,
        Descricao = vm.Descricao
    };
}
