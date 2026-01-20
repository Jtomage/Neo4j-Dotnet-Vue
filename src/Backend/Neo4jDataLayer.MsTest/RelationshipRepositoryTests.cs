using Infrastructure.GraphDBObjects;
using Infrastructure.Validation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Neo4j.Driver;
using Neo4jDataLayer.Repository;

namespace Neo4jDataLayer.MsTest;

[TestClass]
public sealed class RelationshipRepositoryTests
{

  private IServiceProvider _provider;

  public RelationshipRepositoryTests()
  {
    var config = new Neo4jConfig()
    {
      Uri = "neo4j://localhost:7687",
      User = "neo4j",
      Password = "password1",
    };

    var collection = new ServiceCollection()
      .AddSingleton(Options.Create(config))
      .AddSingleton(x =>
      {
        var options = x.GetRequiredService<IOptions<Neo4jConfig>>();

        // validate options
        var vr = options.Value.Validate();
        if (!vr.IsValid)
          throw new ValidationException(vr);

        var driver = GraphDatabase.Driver
        (
          options.Value.Uri,
          AuthTokens.Basic(options.Value.User, options.Value.Password)
        );

        // Optional: Connectivity check to fail-fast on startup
        driver.VerifyConnectivityAsync().GetAwaiter().GetResult();

        return driver;
      })
      .AddScoped<Neo4jDatabase>(x =>
      {
        var driver = x.GetRequiredService<IDriver>();
        return new Neo4jDatabase(driver, "neo4j");
      });

    _provider = collection.BuildServiceProvider();
  }

  [TestMethod]
  public async Task Test1_InsertRelationship()
  {
    // Arrange
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    // create nodes
    var startNode = CreateStartNode();
    var endNode = CreateEndNode();
    var nodeRepo = new NodeRepository(db);
    await nodeRepo.InsertAsync(startNode, default);
    await nodeRepo.InsertAsync(endNode, default);

    // insert relationship
    var relationship = new Relationship("Test Label", startNode.NodeId, endNode.NodeId);
    var RelationshipRepo = new RelationshipRepository(db);
    var result = await RelationshipRepo.InsertAsync(relationship, default);

    Assert.IsNotNull(result);
    Assert.IsNotNull(result.ElementId);
    Assert.AreEqual(startNode.NodeId, relationship.StartNodeId);
    Assert.AreEqual(endNode.NodeId, relationship.EndNodeId);
  }

  [TestMethod]
  public async Task Test2_GetRelationship()
  {
    // Arrange
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    // create relationship
    var startNode = CreateStartNode();
    var endNode = CreateEndNode();
    var relationship = new Relationship("Test Label", startNode.NodeId, endNode.NodeId);

    var relationshipRepo = new RelationshipRepository(db);

    // Act
    var result = await relationshipRepo.GetAsync(relationship, default);

    Assert.IsNotNull(result);
    CollectionAssert.AreEquivalent(relationship.Properties, result.Properties);
  }

  [TestMethod]
  public async Task Test3_UpdateRelationship()
  {
    // Arrange
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    // create relationship
    var startNode = CreateStartNode();
    var endNode = CreateEndNode();
    var relationship = new Relationship("Test Label", startNode.NodeId, endNode.NodeId);

    var updateRelationship = new Relationship("Test Label", startNode.NodeId, endNode.NodeId);
    updateRelationship.AddProperty("update", "Updated Label");

    // Act
    var relationshipRepo = new RelationshipRepository(db);
    var result = await relationshipRepo.UpdateAsync(relationship, updateRelationship, default);

    // Assert
    Assert.IsNotNull(result);
    CollectionAssert.AreEquivalent(updateRelationship.Properties, result.Properties);
  }

  [TestMethod]
  public async Task Test4_DeleteRelationship()
  {
    // Arrange
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    // create relationship
    var startNode = CreateStartNode();
    var endNode = CreateEndNode();
    var relationship = new Relationship("Test Label", startNode.NodeId, endNode.NodeId);

    // Act
    var relationshipRepo = new RelationshipRepository(db);
    var result = await relationshipRepo.DeleteAsync(relationship, default);

    Assert.IsTrue(result);

    var getRel = await relationshipRepo.GetAsync(relationship, default);

    // Assert
    Assert.IsNull(getRel);

    // delete nodes
    var nodeRepo = new NodeRepository(db);
    await nodeRepo.DeleteAsync(startNode, default);
    await nodeRepo.DeleteAsync(endNode, default);
  }

  private Node CreateStartNode()
  {
    var labels = new List<string>() { "Test Label" };
    var nodeId = Guid.Parse("D6833E7C-8505-41CA-9073-362D55700797");

    // create node
    var node = new Node(labels, nodeId);
    node.AddProperty("info", "starting node");

    return node;
  }

  private Node CreateEndNode()
  {
    var labels = new List<string>() { "Test Label" };
    var nodeId = Guid.Parse("CC811F0C-F481-4A61-BDDF-677CBD7B4538");

    // create node
    var node = new Node(labels, nodeId);
    node.AddProperty("info", "ending node");

    return node;
  }

}
