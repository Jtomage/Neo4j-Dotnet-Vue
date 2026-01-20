namespace Infrastructure.Validation
{
  /// <summary>
  /// Basically using a build pattern to validate values and add them to a list
  /// </summary>
  public class ValidationInspector
  {

    public ValidationResults ValidationResults { get; private set; }

    public ValidationInspector()
    {
      ValidationResults = new ValidationResults();
    }

    public void InvalidOnNullOrEmpty(string? argument, string? paramName = default)
    {
      try
      {
        ArgumentException.ThrowIfNullOrEmpty(argument, paramName);
      }
      catch (Exception ex)
      {
        ValidationResults.AddException(ex);
      }
    }

    public void InvalidOnNullOrWhiteSpace(string? argument, string? paramName = default)
    {
      try
      {
        ArgumentException.ThrowIfNullOrWhiteSpace(argument, paramName);
      }
      catch (Exception ex)
      {
        ValidationResults.AddException(ex);
      }
    }

    public void InvalidOnNull(object? argument, string? paramName = default)
    {
      try
      {
        ArgumentNullException.ThrowIfNull(argument, paramName);
      }
      catch (Exception ex)
      {
        ValidationResults.AddException(ex);
      }
    }

    /// <summary>
    /// Generic Method to Capture any Common Throws
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="throwOn"></param>
    /// <param name="argument"></param>
    /// <param name="paramName"></param>
    public void InvalidOn<T>(Action<T, string?> throwOn, T argument, string? paramName = default)
    {
      try
      {
        throwOn(argument, paramName);
      }
      catch (Exception ex)
      {
        ValidationResults.AddException(ex);
      }
    }

    public void Import(ValidationResults vr)
    {
      ValidationResults.Import(vr);
    }
  }
}
