using System.ComponentModel.DataAnnotations;
using PetShop.Domain.Entities;
namespace PetShop.Web.Models;

public class ProdutoForm
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(120)]
    public string Nome { get; set; } = "";
    [Required(ErrorMessage = "Informe o preço."), Display(Name = "Preço (R$)")]
    public decimal? Preco { get; set; }
    [Required(ErrorMessage = "Informe a quantidade.")]
    public int? Quantidade { get; set; }
    [Required(ErrorMessage = "Selecione uma categoria."), Display(Name = "Categoria")]
    public int? CategoriaId { get; set; }

    public Produto ParaEntidade(int id = 0) => new()
    { Id = id, Nome = Nome, Preco = Preco ?? 0, Quantidade = Quantidade ?? -1, CategoriaId = CategoriaId ?? 0 };
    public static ProdutoForm De(Produto p) => new()
    { Nome = p.Nome, Preco = p.Preco, Quantidade = p.Quantidade, CategoriaId = p.CategoriaId };
}
