using EstoqueLoja.Application.DTOs;
using EstoqueLoja.Application.Interfaces;
using EstoqueLoja.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueLoja.Web.Controllers.Api;

// API REST da Entidade Pai (opcional no enunciado): /api/categorias
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    // GET /api/categorias
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaResponse>>> ObterTodas()
    {
        return Ok(await _categoriaService.ListarAsync());
    }

    // GET /api/categorias/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaResponse>> ObterPorId(int id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        if (categoria == null) return NotFound(new { mensagem = $"Categoria {id} não encontrada." });
        return Ok(categoria);
    }

    // POST /api/categorias
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoriaResponse>> Criar([FromBody] CategoriaRequest request)
    {
        try
        {
            var criada = await _categoriaService.CriarAsync(request);
            return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
        }
        catch (NegocioException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // PUT /api/categorias/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaResponse>> Atualizar(int id, [FromBody] CategoriaRequest request)
    {
        try
        {
            await _categoriaService.AtualizarAsync(id, request);
            return Ok(await _categoriaService.ObterPorIdAsync(id));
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

    // DELETE /api/categorias/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _categoriaService.RemoverAsync(id);
            return NoContent();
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
}
