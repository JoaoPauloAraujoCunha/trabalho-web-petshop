using PetShop.Domain.Entities;
namespace PetShop.Web.Models;

public record ProdutoResposta(int Id, string Nome, decimal Preco, int Quantidade, int CategoriaId, string? CategoriaNome)
{
    public static ProdutoResposta De(Produto p) => new(p.Id, p.Nome, p.Preco, p.Quantidade, p.CategoriaId, p.Categoria?.Nome);
}
