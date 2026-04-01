namespace Domain.Exceptions;

public class ReportNotFoundException : DomainException
{
    public Guid RequestId { get; }
    
    public ReportNotFoundException(Guid requestId)
        : base($"Report request with id {requestId} not found")
    {
        RequestId = requestId;
    }
    
    public ReportNotFoundException(Guid requestId, Exception innerException)
        : base($"Report request with id {requestId} not found", innerException)
    {
        RequestId = requestId;
    }
}