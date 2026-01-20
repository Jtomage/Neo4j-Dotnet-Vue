namespace Infrastructure.GraphDBObjects;

public class GraphData : IAggregateRoot
{
  public List<Node> Nodes { get; private set; }

  public List<Relationship> Relationships { get; private set; }

  public GraphData()
  {
    Nodes = new List<Node>();
    Relationships = new List<Relationship>();
  }

  public GraphData(List<Node> nodes, List<Relationship> relationships)
  {
    Nodes = nodes;
    Relationships = relationships;
  }

  public void AddNode(Node node)
  {
    Nodes.Add(node);
  }

  public void AddRelationship(Relationship relationship)
  {
    Relationships.Add(relationship);
  }

}
