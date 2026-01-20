using Infrastructure.GraphDBObjects;
using Infrastructure.Validation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Neo4j.Driver;
using Neo4jDataLayer.Repository;

namespace Neo4jDataLayer.MsTest;

/// <summary>
/// Added this test as xunit had a problem
/// running the a sequenital test without parallel
/// </summary>
[TestClass]
public sealed class NodeRepositoryTests
{
  private IServiceProvider _provider;

  public NodeRepositoryTests()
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
  public async Task Test1_InsertNode()
  {
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    NodeRepository nodeRepo = new NodeRepository(db);

    var node = CreateNode();

    var resultNode = await nodeRepo.InsertAsync(node, default);

    Assert.IsNotNull(resultNode);
    CollectionAssert.AreEquivalent(node.Labels, resultNode.Labels);
    CollectionAssert.AreEquivalent(node.Properties, resultNode.Properties);
  }


  [TestMethod]
  public async Task Test2_GetNode()
  {
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    NodeRepository nodeRepo = new NodeRepository(db);

    var node = CreateNode();

    var result = await nodeRepo.GetAsync(node, default);

    Assert.IsNotNull(result);
    CollectionAssert.AreEquivalent(node.Labels, result.Labels);
    CollectionAssert.AreEquivalent(node.Properties, result.Properties);
  }

  [TestMethod]
  public async Task Test3_UpdateNode()
  {
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    NodeRepository nodeRepo = new NodeRepository(db);

    var oldNode = CreateNode();
    var updateNode = CreateNode();
    updateNode.Properties.Add("newProperty", "This is A new property");

    var result = await nodeRepo.UpdateAsync(oldNode, updateNode, default);

    Assert.IsNotNull(result);
    CollectionAssert.AreEquivalent(updateNode.Labels, result.Labels);
    CollectionAssert.AreEquivalent(updateNode.Properties, result.Properties);

    var getNode = await nodeRepo.GetAsync(updateNode, default);
    Assert.IsNotNull(getNode);
    CollectionAssert.AreEquivalent(updateNode.Labels, getNode.Labels);
    CollectionAssert.AreEquivalent(updateNode.Properties, getNode.Properties);
  }

  [TestMethod]
  public async Task Test4_DeleteNode()
  {
    var db = _provider.GetRequiredService<Neo4jDatabase>();

    NodeRepository nodeRepo = new NodeRepository(db);

    var deleteNode = CreateNode();

    var result = await nodeRepo.DeleteAsync(deleteNode, default);

    Assert.IsTrue(result);

    var getNode = await nodeRepo.GetAsync(deleteNode, default);
    Assert.IsNull(getNode);
  }

  private Node CreateNode()
  {
    var labels = new List<string>() { "Test Label" };
    var nodeId = Guid.Parse("4F9FE8A9-8B68-4F42-9634-353143A0572B");

    // create node
    var node = new Node(labels, nodeId);
    node.AddProperty("test", "testing testing");

    return node;
  }

}
