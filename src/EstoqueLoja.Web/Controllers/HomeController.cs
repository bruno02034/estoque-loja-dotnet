using System.Diagnostics;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Web.Models;
using EstoqueLoja.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueLoja.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICategoriaService _categoriaService;
    private readonly IProdutoService _produtoService;

    public HomeController(ICategoriaService categoriaService, IProdutoService produtoService)
    {
        _categoriaService = categoriaService;
        _produtoService = produtoService;
    }

    // Painel inicial com um resumo do estoque
    public async Task<IActionResult> Index()
    {
        var categorias = await _categoriaService.ListarAsync();
        var produtos = (await _produtoService.ListarAsync()).ToList();

        var model = new PainelViewModel
        {
            TotalCategorias = categorias.Count(),
            TotalProdutos = produtos.Count,
            TotalItensEmEstoque = produtos.Sum(p => p.Quantidade),
            ValorTotalEstoque = produtos.Sum(p => p.Preco * p.Quantidade)
        };
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
