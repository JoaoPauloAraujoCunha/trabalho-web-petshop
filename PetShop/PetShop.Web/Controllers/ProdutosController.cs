using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetShop.Application.Services;
using PetShop.Domain.Exceptions;
using PetShop.Web.Models;
namespace PetShop.Web.Controllers;

public class ProdutosController(ProdutoService service, CategoriaService categorias) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());

    [HttpGet]
    public async Task<IActionResult> Criar()
    {
        await CarregarCategoriasAsync();
        return View(new ProdutoForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(ProdutoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.CadastrarAsync(form.ParaEntidade());
                TempData["Sucesso"] = "Cadastro realizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (RegistroNaoEncontradoException) { return NotFound(); }
        }
        await CarregarCategoriasAsync(form.CategoriaId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var form = ProdutoForm.De(await service.ObterAsync(id));
            ViewBag.Id = id;
            await CarregarCategoriasAsync(form.CategoriaId);
            return View(form);
        }
        catch (RegistroNaoEncontradoException) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ProdutoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.AtualizarAsync(form.ParaEntidade(id));
                TempData["Sucesso"] = "Registro atualizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (RegistroNaoEncontradoException) { return NotFound(); }
        }
        ViewBag.Id = id;
        await CarregarCategoriasAsync(form.CategoriaId);
        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Excluir(int id)
    {
        try { return View(await service.ObterAsync(id)); }
        catch (RegistroNaoEncontradoException) { return NotFound(); }
    }

    [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        try
        {
            await service.ExcluirAsync(id);
            TempData["Sucesso"] = "Registro excluído com sucesso.";
        }
        catch (RegraNegocioException ex) { TempData["Erro"] = ex.Message; }
        catch (RegistroNaoEncontradoException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarCategoriasAsync(int? selecionada = null)
    {
        ViewBag.Categorias = new SelectList(await categorias.ListarAsync(), "Id", "Nome", selecionada);
    }
}
