namespace Silvern.Application.Exceptions;

public class ValidationException : Exception
{
    private const string DefaultMessage = "Uno o más campos no son válidos";

    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors) : base(DefaultMessage)
    {
        Errors = errors;
    }
}
