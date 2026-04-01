namespace Infrastructure.Exceptions;

public class DatabaseException : InfrastructureException
{
    public string Operation { get; }
    
    public DatabaseException(string operation, string message) 
        : base($"Database error during {operation}: {message}")
    {
        Operation = operation;
    }
    
    public DatabaseException(string operation, string message, Exception innerException) 
        : base($"Database error during {operation}: {message}", innerException)
    {
        Operation = operation;
    }
}