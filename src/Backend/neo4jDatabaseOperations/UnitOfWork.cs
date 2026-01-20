using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;
using Neo4j.Driver;
using Neo4jDataLayer.Repository;

namespace Neo4jDataLayer
{
  internal class UnitOfWork : IUnitOfWork
  {

    public Neo4jDatabase Database { get; private set; }
    private IAsyncSession _session;
    private IAsyncTransaction? _transaction;

    public UnitOfWork(Neo4jDatabase db)
    {
      Database = db;
      _session = db.CreateSession();
    }

    #region Transactions

    public async Task BeginTransaction()
    {
      if (_transaction != null)
        throw new InvalidOperationException("Transaction Already Created");

      _transaction = await _session.BeginTransactionAsync();
    }

    public async Task CommitTransaction()
    {
      if (_transaction != null)
      {
        await _transaction.CommitAsync();
        _transaction = null;
      }
    }

    public async Task RollbackTransaction()
    {
      if (_transaction != null)
      {
        await _transaction.RollbackAsync();
        _transaction = null;
      }
    }

    #endregion

    public IRepository<T> CreateRepository<T>() where T : AEntity
    {
      Type typeT = typeof(T);

      if (typeT == typeof(Node))
        return (IRepository<T>)new NodeRepository(this);
      else if (typeT == typeof(Relationship))
        return (IRepository<T>)new RelationshipRepository(this);

      // should not happen but in case
      throw new InvalidOperationException("Unable to create repository, invalid type");
    }

    internal async Task<IResultCursor> RunQueryAsync(string cypherQuery, Dictionary<string, object> parameters)
    {
      if (_transaction != null)
      {
        var cursor = await _transaction.RunAsync(cypherQuery, parameters);
        return cursor;
      }

      throw new InvalidOperationException("Transaction is null");
    }

    /// <summary>
    /// Dispose of session
    /// </summary>
    /// <returns></returns>
    public async ValueTask DisposeAsync()
    {
      if (_transaction != null)
      {
        await _transaction.RollbackAsync();
      }
      if (_session != null)
      {
        await _session.DisposeAsync();
      }
    }
  }
}
