using Microsoft.EntityFrameworkCore;
using PetShop.Domain.Entities;
using PetShop.Domain.Interfaces;
using PetShop.Infrastructure.Context;
namespace PetShop.Infrastructure.Repositories;

public class ProdutoRepository(PetShopDbContext context) : Repository<Produto>(context), IProdutoRepository
{
    protected override IQueryable<Produto> Consulta => base.Consulta.Include(p => p.Categoria);
    public Task<bool> ExisteNaCategoriaAsync(int categoriaId) =>
        Context.Produtos.AnyAsync(p => p.CategoriaId == categoriaId);
}
