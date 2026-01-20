using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;

namespace ApplicationLayer.Commands
{
  public class InsertCommand<T> : IApplicationCommand<T, T>
    where T : AEntity
  {

    public required T Entity { get; set; }

    async Task<T> IApplicationCommand<T, T>.ExecuteAsync(IRepository<T> repo, CancellationToken cancellationToken)
    {
      var resultNode = await repo.InsertAsync(Entity, cancellationToken);
      return resultNode;
    }
  }
}
