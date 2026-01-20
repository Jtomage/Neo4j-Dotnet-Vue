using System.Collections.ObjectModel;

namespace Infrastructure.Validation;

public class ValidationResults
{
  private List<Exception> _exceptions = [];
  public ReadOnlyCollection<Exception> Exceptions { get => _exceptions.AsReadOnly(); }

  public bool IsValid { get; private set; } = true;

  public void AddException(Exception exception)
  {
    IsValid = false;
    _exceptions.Add(exception);
  }

  /// <summary>
  /// when validation results need to be chained together
  /// </summary>
  /// <param name="validationResults"></param>
  public void Import(ValidationResults validationResults)
  {
    // only change if NOT valid
    if (!validationResults.IsValid)
      IsValid = false;

    _exceptions.AddRange(validationResults.Exceptions);
  }
}
