using Microsoft.AspNetCore.Mvc;
using PetShop.Application.Services;
using PetShop.Domain.Exceptions;
using PetShop.Web.Models;
namespace PetShop.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController(ProdutoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoResposta>>> ListarApi() =>
        Ok((await service.ListarAsync()).Select(ProdutoResposta.De));

    [HttpGet("{id:int}", Name = "ObterProduto")]
    public async Task<ActionResult<ProdutoResposta>> ObterApi(int id)
    {
        try { return Ok(ProdutoResposta.De(await service.ObterAsync(id))); }
        catch (RegistroNaoEncontradoException ex) { return NotFound(new { mensagem = ex.Message }); }
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoResposta>> CriarApi([FromBody] ProdutoForm form)
    {
        try
        {
            var produto = ProdutoResposta.De(await service.CadastrarAsync(form.ParaEntidade()));
            return CreatedAtRoute("ObterProduto", new { id = produto.Id }, produto);
        }
        catch (RegraNegocioException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (RegistroNaoEncontradoException ex) { return NotFound(new { mensagem = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarApi(int id, [FromBody] ProdutoForm form)
    {
        try { await service.AtualizarAsync(form.ParaEntidade(id)); return NoContent(); }
        catch (RegraNegocioException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (RegistroNaoEncontradoException ex) { return NotFound(new { mensagem = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirApi(int id)
    {
        try { await service.ExcluirAsync(id); return NoContent(); }
        catch (RegraNegocioException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch (RegistroNaoEncontradoException ex) { return NotFound(new { mensagem = ex.Message }); }
    }
}
