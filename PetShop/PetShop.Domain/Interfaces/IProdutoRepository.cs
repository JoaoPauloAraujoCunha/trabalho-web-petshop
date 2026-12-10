using PetShop.Domain.Entities;
namespace PetShop.Domain.Interfaces;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<bool> ExisteNaCategoriaAsync(int categoriaId);
}
