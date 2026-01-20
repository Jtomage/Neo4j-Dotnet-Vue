using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;

namespace ApplicationLayer;

public class ApplicationInvoker<TInput> where TInput : AEntity
{

  private IRepository<TInput> _repository;

  public ApplicationInvoker(IRepository<TInput> repository)
  {
    _repository = repository;
  }

  public async Task<TOutput> ExecuteAsync<TOutput>(IApplicationCommand<TInput, TOutput> command, CancellationToken cancellationToken)
  {
    return await command.ExecuteAsync(_repository, cancellationToken);
  }

}
