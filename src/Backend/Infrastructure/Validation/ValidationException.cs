using System.Collections.ObjectModel;

namespace Infrastructure.Validation
{
  public class ValidationException : Exception
  {

    public ReadOnlyCollection<Exception> ValidationExceptions { get; private set; }

    public ValidationException(ValidationResults vr)
      : base("Validation Errors")
    {
      ValidationExceptions = vr.Exceptions;
    }

  }
}
