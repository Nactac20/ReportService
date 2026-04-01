namespace Application.Exceptions;

public class AppValidationException : ApplicationException
{
    public Dictionary<string, string[]> Errors { get; }
    
    public AppValidationException(Dictionary<string, string[]> errors)
        : base("Validation failed")
    {
        Errors = errors;
    }
    
    public AppValidationException(string property, string error)
        : base("Validation failed")
    {
        Errors = new Dictionary<string, string[]>
        {
            { property, new[] { error } }
        };
    }
}