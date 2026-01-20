using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;

namespace ApplicationLayer.Commands
{
  public class UpdateCommand<T> : IApplicationCommand<T, T>
    where T : AEntity
  {
    public required T Entity { get; set; }

    public required T OldEntity { get; set; }

    async Task<T> IApplicationCommand<T, T>.ExecuteAsync(IRepository<T> repo, CancellationToken cancellationToken)
    {
      var resultNode = await repo.UpdateAsync(OldEntity, Entity, cancellationToken);
      return resultNode;
    }
  }
}
