using Infrastructure.GraphDBObjects;
using Infrastructure.Repository;
using Infrastructure.Validation;
using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;

namespace Neo4jDataLayer.Repository;

public class RelationshipRepository : IRepository<Relationship>
{
  private readonly Neo4jDatabase? _db;

  private readonly UnitOfWork? _unitOfWork;

  [ActivatorUtilitiesConstructor]
  public RelationshipRepository(Neo4jDatabase db)
  {
    _db = db;
  }

  internal RelationshipRepository(UnitOfWork uow)
  {
    _unitOfWork = uow;
  }

  public async Task<bool> DeleteAsync(Relationship entity, CancellationToken cancellationToken)
  {
    var vr = entity.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    var cypherQuery = $"MATCH (a {{NodeId: $startNodeId}})-[r:`{entity.Type}`]->(b {{NodeId: $endNodeId}}) " +
      "DELETE r";

    var parameters = new Dictionary<string, object>()
    {
      { "startNodeId", entity.StartNodeId.ToString() },
      { "endNodeId", entity.EndNodeId.ToString() },
      { "props", entity.Properties }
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

  public async Task<Relationship?> GetAsync(Relationship entity, CancellationToken cancellationToken)
  {
    var vr = entity.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    var cypherQuery = $"MATCH (a {{NodeId: $startNodeId}})-[r:`{entity.Type}`]->(b {{NodeId: $endNodeId}}) " +
      $"RETURN a.NodeId as StartNodeId, r, b.NodeId as EndNodeId";

    var parameters = new Dictionary<string, object>()
    {
      { "startNodeId", entity.StartNodeId.ToString() },
      { "endNodeId", entity.EndNodeId.ToString() },
      { "props", entity.Properties }
    };

    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      var resultRelationship = await CursorToRelationship(cursor);
      return resultRelationship;
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      var resultRelationship = await session.ExecuteWriteAsync(async tx =>
      {
        var cursor = await tx.RunAsync(cypherQuery, parameters);
        var relationship = await CursorToRelationship(cursor);
        return relationship;
      });
      return resultRelationship;
    }

    throw new InvalidOperationException("Unknown Error");
  }

  public async Task<Relationship> InsertAsync(Relationship entity, CancellationToken cancellationToken)
  {
    // validate insert
    var vr = entity.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    //create query
    var cypherQuery = "MATCH (a {NodeId: $startNodeId}), " +
                      "(b {NodeId: $endNodeId}) " +
                      $"MERGE (a)-[r:`{entity.Type}`]->(b) " +
                      "SET r += $props " +
                      "RETURN a.NodeId AS StartNodeId, " +
                      "r, " +
                      "b.NodeId AS EndNodeId";

    var parameters = new Dictionary<string, object>()
    {
      { "startNodeId", entity.StartNodeId.ToString() },
      { "endNodeId", entity.EndNodeId.ToString() },
      { "props", entity.Properties }
    };

    Relationship? resultRelationship = null;

    // check unit of work first
    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      resultRelationship = await CursorToRelationship(cursor);
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      resultRelationship = await session.ExecuteWriteAsync(async tx =>
      {
        var cursor = await tx.RunAsync(cypherQuery, parameters);
        var relationship = await CursorToRelationship(cursor);
        return relationship;
      });
    }

    if (resultRelationship != null)
      return resultRelationship;

    throw new InvalidOperationException("Unknown Error");
  }

  public async Task<Relationship> UpdateAsync(Relationship oldEntity, Relationship newEntity, CancellationToken cancellationToken)
  {
    var vr = oldEntity.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    vr = newEntity.Validate();
    if (!vr.IsValid)
      throw new ValidationException(vr);

    if (oldEntity.Type != newEntity.Type)
      throw new ArgumentException("oldEntity and newEntity types do NOT match");

    if (oldEntity.StartNodeId != newEntity.StartNodeId || oldEntity.EndNodeId != newEntity.EndNodeId)
      throw new ArgumentException("oldEntity and newEntity node ids do NOT match");

    var cypherQuery = $"MATCH (a {{NodeId: $startNodeId}})-[r:`{newEntity.Type}`]->(b {{NodeId: $endNodeId}}) " +
      "SET r += $props " +
      "RETURN a.NodeId AS StartNodeId, " +
      "r, " +
      "b.NodeId AS EndNodeId";

    var parameters = new Dictionary<string, object>()
    {
      { "startNodeId", newEntity.StartNodeId.ToString() },
      { "endNodeId", newEntity.EndNodeId.ToString() },
      { "props", newEntity.Properties }
    };

    Relationship? resultRelationship = null;

    // check unit of work first
    if (_unitOfWork != null)
    {
      var cursor = await _unitOfWork.RunQueryAsync(cypherQuery, parameters);
      resultRelationship = await CursorToRelationship(cursor);
    }
    else if (_db != null)
    {
      await using var session = _db.CreateSession();
      resultRelationship = await session.ExecuteWriteAsync(async tx =>
      {
        var cursor = await tx.RunAsync(cypherQuery, parameters);
        var relationship = await CursorToRelationship(cursor);
        return relationship;
      });
    }

    if (resultRelationship != null)
      return resultRelationship;

    throw new InvalidOperationException("Unknown Error");
  }

  private async Task<Relationship?> CursorToRelationship(IResultCursor cursor)
  {

    if (await cursor.FetchAsync())
    {
      // should only be 1 record 
      var record = cursor.Current;
      var tRel = record["r"].As<IRelationship>();

      var relationship = new Relationship
      (
        tRel.Type,
        Guid.Parse(record["StartNodeId"].As<string>()),
        Guid.Parse(record["EndNodeId"].As<string>()),
        tRel.Properties.ToDictionary()
      )
      {
        ElementId = tRel.ElementId
      };

      return relationship;
    }

    // no results
    return null;
  }
}
