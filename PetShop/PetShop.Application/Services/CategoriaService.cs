using PetShop.Domain.Entities;
using PetShop.Domain.Exceptions;
using PetShop.Domain.Interfaces;
namespace PetShop.Application.Services;

public class CategoriaService(IRepository<Categoria> categorias, IProdutoRepository produtos)
{
    public Task<IReadOnlyList<Categoria>> ListarAsync() => categorias.ListarAsync();
    public async Task<Categoria> ObterAsync(int id) => await categorias.ObterAsync(id)
        ?? throw new RegistroNaoEncontradoException("Categoria não encontrada.");

    public async Task<Categoria> CadastrarAsync(Categoria categoria)
    {
        Validar(categoria);
        await categorias.AdicionarAsync(categoria);
        return categoria;
    }
    public async Task AtualizarAsync(Categoria categoria)
    {
        await ObterAsync(categoria.Id);
        Validar(categoria);
        await categorias.AtualizarAsync(categoria);
    }
    public async Task ExcluirAsync(int id)
    {
        var categoria = await ObterAsync(id);
        if (await produtos.ExisteNaCategoriaAsync(id))
            throw new RegraNegocioException("Não é possível excluir uma categoria com produtos vinculados.");
        await categorias.ExcluirAsync(categoria);
    }
    private static void Validar(Categoria c)
    {
        c.Nome = c.Nome?.Trim() ?? "";
        c.Descricao = c.Descricao?.Trim() ?? "";
        if (c.Nome.Length is < 1 or > 100)
            throw new RegraNegocioException("Informe um nome de categoria de até 100 caracteres.");
        if (c.Descricao.Length is < 1 or > 250)
            throw new RegraNegocioException("Informe uma descrição de até 250 caracteres.");
        if (c.DataCadastro == default || c.DataCadastro > DateOnly.FromDateTime(DateTime.Today))
            throw new RegraNegocioException("A data de cadastro deve ser válida e não pode ser futura.");
    }
}
