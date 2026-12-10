using PetShop.Domain.Entities;
using PetShop.Domain.Exceptions;
using PetShop.Domain.Interfaces;
namespace PetShop.Application.Services;

public class ProdutoService(IProdutoRepository produtos, IRepository<Categoria> categorias)
{
    public Task<IReadOnlyList<Produto>> ListarAsync() => produtos.ListarAsync();
    public async Task<Produto> ObterAsync(int id) => await produtos.ObterAsync(id)
        ?? throw new RegistroNaoEncontradoException("Produto não encontrado.");

    public async Task<Produto> CadastrarAsync(Produto produto)
    {
        await ValidarAsync(produto);
        await produtos.AdicionarAsync(produto);
        return await ObterAsync(produto.Id);
    }
    public async Task AtualizarAsync(Produto produto)
    {
        await ObterAsync(produto.Id);
        await ValidarAsync(produto);
        await produtos.AtualizarAsync(produto);
    }
    public async Task ExcluirAsync(int id) => await produtos.ExcluirAsync(await ObterAsync(id));

    private async Task ValidarAsync(Produto p)
    {
        p.Nome = p.Nome?.Trim() ?? "";
        if (p.Nome.Length is < 1 or > 120)
            throw new RegraNegocioException("Informe um nome de produto de até 120 caracteres.");
        if (p.Preco <= 0 || p.Preco > 9999999999.99m || decimal.Round(p.Preco, 2) != p.Preco)
            throw new RegraNegocioException("O preço deve ser positivo, ter até duas casas decimais e não exceder R$ 9.999.999.999,99.");
        if (p.Quantidade < 0)
            throw new RegraNegocioException("A quantidade em estoque não pode ser negativa.");
        if (p.CategoriaId <= 0 || await categorias.ObterAsync(p.CategoriaId) is null)
            throw new RegraNegocioException("Selecione uma categoria existente.");
    }
}
