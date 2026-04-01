namespace Domain.Exceptions;

public class MaxRetryCountExceededException : DomainException
{
    public Guid RequestId { get; }
    public int RetryCount { get; }
    public int MaxRetryCount { get; }
    
    public MaxRetryCountExceededException(Guid requestId, int retryCount, int maxRetryCount)
        : base($"Report request {requestId} exceeded max retry count. Current: {retryCount}, Max: {maxRetryCount}")
    {
        RequestId = requestId;
        RetryCount = retryCount;
        MaxRetryCount = maxRetryCount;
    }
    
    public MaxRetryCountExceededException(Guid requestId, int retryCount, int maxRetryCount, Exception innerException)
        : base($"Report request {requestId} exceeded max retry count. Current: {retryCount}, Max: {maxRetryCount}", innerException)
    {
        RequestId = requestId;
        RetryCount = retryCount;
        MaxRetryCount = maxRetryCount;
    }
}