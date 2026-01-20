using Infrastructure.GraphDBObjects;

namespace Infrastructure.Repository
{
  public interface IUnitOfWork : IAsyncDisposable
  {
    Task BeginTransaction();

    Task CommitTransaction();

    Task RollbackTransaction();

    IRepository<T> CreateRepository<T>() where T : AEntity;
  }
}
