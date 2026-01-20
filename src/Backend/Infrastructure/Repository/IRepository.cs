using Infrastructure.GraphDBObjects;

namespace Infrastructure.Repository
{
  public interface IRepository<T> where T : AEntity
  {
    Task<T> InsertAsync(T entity, CancellationToken cancellationToken);

    Task<T> UpdateAsync(T oldEntity, T newEntity, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(T entity, CancellationToken cancellationToken);

    Task<T?> GetAsync(T entity, CancellationToken cancellationToken);

  }
}
