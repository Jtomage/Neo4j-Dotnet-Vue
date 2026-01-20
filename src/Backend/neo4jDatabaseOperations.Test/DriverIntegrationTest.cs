using Microsoft.Extensions.Options;
using Neo4j.Driver;
using Neo4jDataLayer;

namespace neo4jDatabaseOperations.Test;

public class DriverIntegrationTest : IDisposable
{

  private readonly Neo4jDatabase _db;
  private bool disposedValue;

  public DriverIntegrationTest()
  {
    var config = new Neo4jConfig()
    {
      Uri = "neo4j://localhost:7687",
      User = "neo4j",
      Password = "password1"
    };

    var option = Options.Create(config);

    var driver = GraphDatabase.Driver
    (
      option.Value.Uri,
      AuthTokens.Basic(option.Value.User, option.Value.Password)
    );

    driver.VerifyConnectivityAsync().GetAwaiter().GetResult();

    _db = new Neo4jDatabase(driver, "neo4j");
  }

  /// <summary>
  /// Assumes that database has been filed with Movies Data from 
  /// the tutorial
  /// </summary>
  /// <returns></returns>
  [Fact]
  public async Task ReadQueryVerticesTest()
  {
    var query = @"MATCH (n:Person) RETURN n LIMIT 10";

    var result = await _db.ExecuteQueryAsync(query);
    var records = result.Result;

    List<INode> nodes = new List<INode>();
    foreach (var record in records)
    {
      foreach (var key in record.Keys)
      {
        var temp = record[key].As<INode>();
        nodes.Add(temp);
      }
    }
    Assert.Equal(10, nodes.Count);
  }

  [Fact]
  public async Task ReadVerticesEdgesTest()
  {
    var query = @"MATCH (people:Person)-[relatedTo]-(m:Movie {title: ""Cloud Atlas""}) RETURN people, relatedTo, m";

    var result = await _db.ExecuteQueryAsync(query);
    var records = result.Result;

    List<IEntity> entities = new List<IEntity>();
    foreach (var record in records)
    {
      foreach (var keyValPair in record.Values)
      {
        var tempVal = keyValPair.Value;
        if (tempVal is INode node)
          entities.Add(node);
        else if (tempVal is IRelationship relationship)
          entities.Add(relationship);
      }
    }
    Assert.Equal(30, entities.Count);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (!disposedValue)
    {
      if (disposing)
      {
        // dispose managed state (managed objects)
        _db.Driver.Dispose();
      }

      // TODO: free unmanaged resources (unmanaged objects) and override finalizer
      // TODO: set large fields to null
      disposedValue = true;
    }
  }

  // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
  // ~DriverIntegrationTest()
  // {
  //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
  //     Dispose(disposing: false);
  // }

  public void Dispose()
  {
    // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    Dispose(disposing: true);
    GC.SuppressFinalize(this);
  }
}