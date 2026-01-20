using Infrastructure.Validation;

namespace Infrastructure.GraphDBObjects
{
  public class Node : AEntity
  {

    private const string _nodeIdKey = "NodeId";

    public List<string> Labels { get; set; }

    public Guid NodeId
    {
      get
      {
        var tId = Properties[_nodeIdKey].ToString();

        // should never happen
        if (string.IsNullOrWhiteSpace(tId))
          throw new InvalidOperationException("Node Id Property is null");

        return Guid.Parse(tId);
      }
      set
      {
        Properties.Add(_nodeIdKey, value.ToString());
      }
    }

    /// <summary>
    /// Mainly used by frontend
    /// </summary>
    /// <param name="labels"></param>
    /// <param name="nodeId"></param>
    public Node(List<string> labels, Guid nodeId)
    {
      Labels = labels;
      this.NodeId = nodeId;
    }

    /// <summary>
    /// Used by the database to convert to entity
    /// </summary>
    /// <param name="labels"></param>
    /// <param name="properties"></param>
    public Node(List<string> labels, Dictionary<string, object> properties)
    {
      Labels = labels;
      Properties = properties;
    }

    public ValidationResults Validate()
    {
      var inspect = new ValidationInspector();

      inspect.InvalidOn
      (
        (argument, paramName) =>
        {
          if (argument == Guid.Empty)
            throw new ArgumentException("Guid is Empty", paramName);
        },
        NodeId, _nodeIdKey
      );

      return inspect.ValidationResults;
    }
  }
}

