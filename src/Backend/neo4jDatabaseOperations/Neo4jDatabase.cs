using Neo4j.Driver;

namespace Neo4jDataLayer
{
  public class Neo4jDatabase
  {

    public IDriver Driver { get; private set; }

    public string DatabaseName { get; private set; }

    public Neo4jDatabase(IDriver driver, string databaseName)
    {
      Driver = driver;
      DatabaseName = databaseName;
    }

    public IAsyncSession CreateSession()
    {
      var session = Driver.AsyncSession(builder => builder.WithDatabase(DatabaseName));
      return session;
    }

    public async Task<EagerResult<IReadOnlyList<IRecord>>> ExecuteQueryAsync(string query)
    {
      var result = await Driver.ExecutableQuery(query)
        .WithConfig(new QueryConfig(database: DatabaseName))
        .ExecuteAsync();
      return result;
    }
  }
}
