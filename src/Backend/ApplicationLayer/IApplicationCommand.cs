using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;

namespace ApplicationLayer
{
  public interface IApplicationCommand<TInput, TOutput> where TInput : AEntity
  {

    public TInput Entity { get; set; }

    internal Task<TOutput> ExecuteAsync(IRepository<TInput> repo, CancellationToken cancellationToken);
  }
}
