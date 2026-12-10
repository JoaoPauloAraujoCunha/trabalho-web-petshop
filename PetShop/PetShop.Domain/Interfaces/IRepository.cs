namespace PetShop.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<IReadOnlyList<T>> ListarAsync();
    Task<T?> ObterAsync(int id);
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);
    Task ExcluirAsync(T entidade);
}
