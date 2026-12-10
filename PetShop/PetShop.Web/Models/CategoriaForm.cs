using System.ComponentModel.DataAnnotations;
using PetShop.Domain.Entities;
namespace PetShop.Web.Models;

public class CategoriaForm
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = "";
    [Required(ErrorMessage = "Informe a descrição."), StringLength(250), Display(Name = "Descrição")]
    public string Descricao { get; set; } = "";
    [Required(ErrorMessage = "Informe a data."), DataType(DataType.Date), Display(Name = "Data de cadastro")]
    public DateOnly? DataCadastro { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public Categoria ParaEntidade(int id = 0) => new()
    { Id = id, Nome = Nome, Descricao = Descricao, DataCadastro = DataCadastro ?? default };
    public static CategoriaForm De(Categoria c) => new()
    { Nome = c.Nome, Descricao = c.Descricao, DataCadastro = c.DataCadastro };
}
