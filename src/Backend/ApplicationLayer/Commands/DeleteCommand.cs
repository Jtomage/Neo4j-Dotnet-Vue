using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;

namespace ApplicationLayer.Commands
{
  public class DeleteCommand<T> : IApplicationCommand<T, bool>
    where T : AEntity
  {
    public required T Entity { get; set; }

    async Task<bool> IApplicationCommand<T, bool>.ExecuteAsync(IRepository<T> repo, CancellationToken cancellationToken)
    {
      var result = await repo.DeleteAsync(Entity, cancellationToken);
      return result;
    }
  }
}
