namespace Infrastructure.Exceptions;

public class MessageBusException : InfrastructureException
{
    public string QueueName { get; }
    
    public MessageBusException(string queueName, string message) 
        : base($"Message bus error on queue '{queueName}': {message}")
    {
        QueueName = queueName;
    }
    
    public MessageBusException(string queueName, string message, Exception innerException) 
        : base($"Message bus error on queue '{queueName}': {message}", innerException)
    {
        QueueName = queueName;
    }
}

public abstract class InfrastructureException : Exception
{
    protected InfrastructureException(string message) : base(message) { }
    protected InfrastructureException(string message, Exception innerException) : base(message, innerException) { }
}