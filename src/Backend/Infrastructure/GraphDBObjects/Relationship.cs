using Infrastructure.Validation;

namespace Infrastructure.GraphDBObjects;

public class Relationship : AEntity
{
  public string Type { get; private set; }

  public Guid StartNodeId { get; private set; }

  public Guid EndNodeId { get; private set; }

  public Relationship(string type, Guid startNodeId, Guid endNodeId)
    : base()
  {
    Type = type;
    StartNodeId = startNodeId;
    EndNodeId = endNodeId;
  }

  /// <summary>
  /// Mainly used when converting from the database
  /// </summary>
  /// <param name="type"></param>
  /// <param name="startNodeId"></param>
  /// <param name="endNodeId"></param>
  /// <param name="properties"></param>
  public Relationship(string type, Guid startNodeId, Guid endNodeId, Dictionary<string, object> properties)
    : this(type, startNodeId, endNodeId)
  {
    Properties = properties;
  }

  public ValidationResults Validate()
  {
    var inspect = new ValidationInspector();

    //Check start and end node ids
    inspect.InvalidOn
    (
      (argument, paraName) =>
      {
        if (argument == Guid.Empty)
          throw new ArgumentException("Start Node Id is Guid Empty", paraName);

      },
      StartNodeId, nameof(StartNodeId)
    );

    inspect.InvalidOn
    (
      (argument, paraName) =>
      {
        if (argument == Guid.Empty)
          throw new ArgumentException("End Node Id is Guid Empty", paraName);

      },
      EndNodeId, nameof(EndNodeId)
    );

    inspect.InvalidOnNullOrWhiteSpace(Type, nameof(Type));

    return inspect.ValidationResults;
  }

}
