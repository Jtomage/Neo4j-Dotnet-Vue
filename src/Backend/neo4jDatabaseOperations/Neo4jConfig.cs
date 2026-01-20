using Infrastructure.Validation;

namespace Neo4jDataLayer;

public class Neo4jConfig
{
  public string Uri { get; set; } = "";

  public string User { get; set; } = "";

  public string Password { get; set; } = "";

  public ValidationResults Validate()
  {
    var inspect = new ValidationInspector();

    inspect.InvalidOn(ArgumentException.ThrowIfNullOrWhiteSpace, Uri, nameof(Uri));
    inspect.InvalidOn(ArgumentException.ThrowIfNullOrWhiteSpace, User, nameof(User));
    inspect.InvalidOn(ArgumentException.ThrowIfNullOrWhiteSpace, Password, nameof(Password));

    return inspect.ValidationResults;
  }
}
