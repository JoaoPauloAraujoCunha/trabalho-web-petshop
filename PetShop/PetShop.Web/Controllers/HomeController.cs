using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PetShop.Application.Services;
namespace PetShop.Web.Controllers;

public class HomeController(CategoriaService categorias, ProdutoService produtos) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lista = await produtos.ListarAsync();
        ViewBag.Categorias = (await categorias.ListarAsync()).Count;
        ViewBag.Produtos = lista.Count;
        ViewBag.Unidades = lista.Sum(p => (long)p.Quantidade);
        return View();
    }
    [IgnoreAntiforgeryToken]
    public IActionResult Erro()
    {
        var caminho = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;
        if (caminho?.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) == true)
            return Problem(statusCode: 500, title: "Erro interno. Verifique o servidor e o banco de dados.");
        Response.StatusCode = 500;
        return View();
    }
}
