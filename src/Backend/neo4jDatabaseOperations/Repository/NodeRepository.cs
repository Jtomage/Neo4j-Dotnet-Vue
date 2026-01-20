using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;
using Infrastructure.Validation;
using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;

namespace Neo4jDataLayer.Repository;

public class NodeRepository : IRepository<Node>
{

  private readonly Neo4jDatabase? _db;

  private readonly UnitOfWork? _unitOfWork;

  [ActivatorUtilitiesConstructor]
  public NodeRepository(Neo4jDatabase db)
  {
    _db = db;
  }

  internal NodeRepository(UnitOfWork uow)
  {
    _unitOfWork = uow;
  }

  public async Task<bool> DeleteAsync(Node node, CancellationToken cancellationToken)
  {
    var labelStr = string.Join(":", node.Labels.Select(l => $":`{l.Replace("`", "")}`"));

    var cypherQuery = $"MATCH (n{labelStr})" +
                      " WHERE  all(key IN keys($props)" +
                      " WHERE n[key] = $props[key])" +
                      " DETACH DELETE n";

    var parameters = new Dictionary<string, object>
    {
      { "props", node.Properties }
    };

    IResultSummary? summary = null;

    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      summary = await cursor.ConsumeAsync();
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      summary = await session.ExecuteWriteAsync(async tx =>
      {
        // execute query
        var cursor = await tx.RunAsync(cypherQuery, parameters);
        var s = await cursor.ConsumeAsync();
        return s;
      });
    }

    return true;
  }

  public async Task<Node?> GetAsync(Node node, CancellationToken cancellationToken)
  {
    var vr = node.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    var labelStr = string.Join(":", node.Labels.Select(l => $":`{l.Replace("`", "")}`"));

    var cypherQuery = $"MATCH (n{labelStr}) " +
                      "WHERE all(key IN keys($props) " +
                      "WHERE n[key] = $props[key]) " +
                      "RETURN n";

    var parameters = new Dictionary<string, object>
    {
      { "props", node.Properties }
    };

    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      var dbnode = await CursorToNode(cursor);
      return dbnode;
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      var dbNode = await session.ExecuteReadAsync(async tx =>
      {
        var cursor = await tx.RunAsync(cypherQuery, parameters);

        // get the result
        var tNode = await CursorToNode(cursor);
        return tNode;
      });

      return dbNode;
    }

    throw new InvalidOperationException("Unknown Error");
  }

  public async Task<Node> InsertAsync(Node node, CancellationToken cancellationToken)
  {
    //validate insert
    var vr = node.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    var labelsString = string.Join(":", node.Labels.Select(l => $":`{l.Replace("`", "")}`"));

    // create query
    var cypherQuery = $@"
            CREATE (n{labelsString} $props)
            RETURN n";

    var parameters = new Dictionary<string, object>
    {
      { "props", node.Properties }
    };

    Node? resultNode = null;

    // check unit of work first
    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      resultNode = await CursorToNode(cursor);
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      resultNode = await session.ExecuteWriteAsync(async tx =>
      {
        // execute query
        var cursor = await tx.RunAsync(cypherQuery, parameters);

        // get last inserted
        return await CursorToNode(cursor);
      });
    }

    if (resultNode != null)
      return resultNode;

    throw new InvalidOperationException("Unknown Error");
  }

  public async Task<Node> UpdateAsync(Node oldNode, Node newNode, CancellationToken cancellationToken)
  {
    //validate nodes
    var vr = oldNode.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    vr = newNode.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);


    var oldlabelsString = string.Join(":", oldNode.Labels.Select(l => $":`{l.Replace("`", "")}`"));
    var newlabelsString = string.Join(":", newNode.Labels.Select(l => $":`{l.Replace("`", "")}`"));

    // create query
    var cypherQuery = $"MATCH (n{oldlabelsString}) " +
                      "WHERE all(key IN keys($oldRrops) " +
                      "WHERE n[key] = $oldRrops[key])" +
                      "SET n += $newProps " +
                      "RETURN n";

    var parameters = new Dictionary<string, object>
    {
      { "oldRrops", oldNode.Properties },
      { "newProps", newNode.Properties }
    };

    Node? resultNode = null;

    // check unit of work first
    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      resultNode = await CursorToNode(cursor);
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      resultNode = await session.ExecuteWriteAsync(async tx =>
      {
        // execute query
        var cursor = await tx.RunAsync(cypherQuery, parameters);

        // get last inserted
        return await CursorToNode(cursor);
      });
    }

    if (resultNode != null)
      return resultNode;

    throw new InvalidOperationException("Unknown Error");
  }

  private async Task<Node?> CursorToNode(IResultCursor cursor)
  {
    if (await cursor.FetchAsync())
    {
      var tNode = cursor.Current[0].As<INode>();  //should only be 1 record
      var node = new Node(tNode.Labels.ToList(), tNode.Properties.ToDictionary())
      {
        ElementId = tNode.ElementId
      };
      return node;
    }

    // no results found
    return null;
  }
}
