using Microsoft.AspNetCore.Mvc;

using PetShop.Application.Services;
using PetShop.Domain.Exceptions;
using PetShop.Web.Models;
namespace PetShop.Web.Controllers;

public class CategoriasController(CategoriaService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());

    [HttpGet]
    public IActionResult Criar()
    {

        return View(new CategoriaForm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CategoriaForm form)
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

        return View(form);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        try
        {
            var form = CategoriaForm.De(await service.ObterAsync(id));
            ViewBag.Id = id;

            return View(form);
        }
        catch (RegistroNaoEncontradoException) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, CategoriaForm form)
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
    }
