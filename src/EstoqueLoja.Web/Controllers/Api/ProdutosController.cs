using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueLoja.Web.Controllers.Api;

// API REST da Entidade Filha: /api/produtos
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    // GET /api/produtos
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProdutoResponse>>> ObterTodos()
    {
        return Ok(await _produtoService.ListarAsync());
    }

    // GET /api/produtos/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(int id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        if (produto == null) return NotFound(new { mensagem = $"Produto {id} não encontrado." });
        return Ok(produto);
    }

    // POST /api/produtos
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProdutoResponse>> Criar([FromBody] ProdutoRequest request)
    {
        try
        {
            var criado = await _produtoService.CriarAsync(request);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (NegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // PUT /api/produtos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponse>> Atualizar(int id, [FromBody] ProdutoRequest request)
    {
        try
        {
            await _produtoService.AtualizarAsync(id, request);
            return Ok(await _produtoService.ObterPorIdAsync(id));
        }
        catch (NaoEncontradoException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (NegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // DELETE /api/produtos/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _produtoService.RemoverAsync(id);
            return NoContent();
        }
        catch (NaoEncontradoException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }
}
