
namespace Infrastructure.GraphDBObjects;

public abstract class AEntity
{
  public string? ElementId { get; set; }

  public Dictionary<string, object> Properties { get; protected set; }

  public AEntity()
  {
    Properties = new Dictionary<string, object>();
  }

  public virtual void AddProperty(string key, object value)
  {
    Properties.Add(key, value);
  }

  public virtual bool RemoveProperty(string key)
  {
    return Properties.Remove(key);
  }

}
