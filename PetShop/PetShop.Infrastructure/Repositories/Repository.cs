using Microsoft.EntityFrameworkCore;
using Npgsql;
using PetShop.Domain.Exceptions;
using PetShop.Domain.Interfaces;
using PetShop.Infrastructure.Context;
namespace PetShop.Infrastructure.Repositories;

public class Repository<T>(PetShopDbContext context) : IRepository<T> where T : class
{
    protected PetShopDbContext Context { get; } = context;
    protected virtual IQueryable<T> Consulta => Context.Set<T>().AsNoTracking();
    public async Task<IReadOnlyList<T>> ListarAsync() =>
        await Consulta.OrderBy(e => EF.Property<int>(e, "Id")).ToListAsync();
    public Task<T?> ObterAsync(int id) =>
        Consulta.SingleOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public async Task AdicionarAsync(T entidade)
    {
        Context.Set<T>().Add(entidade);
        await SalvarAsync();
    }
    public async Task AtualizarAsync(T entidade)
    {
        Context.Entry(entidade).State = EntityState.Modified;
        await SalvarAsync();
    }
    public async Task ExcluirAsync(T entidade)
    {
        Context.Entry(entidade).State = EntityState.Deleted;
        await SalvarAsync();
    }
    private async Task SalvarAsync()
    {
        try { await Context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            Context.ChangeTracker.Clear();
            throw new RegistroNaoEncontradoException("O registro não existe mais.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg &&
            (pg.SqlState == PostgresErrorCodes.ForeignKeyViolation || pg.SqlState == PostgresErrorCodes.CheckViolation))
        {
            Context.ChangeTracker.Clear();
            throw new RegraNegocioException("Operação não permitida: verifique os vínculos e valores informados.");
        }
    }
}
