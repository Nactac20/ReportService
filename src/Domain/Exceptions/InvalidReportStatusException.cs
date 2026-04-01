namespace Domain.Exceptions;

public class InvalidReportStatusException : DomainException
{
    public Guid RequestId { get; }
    public string CurrentStatus { get; }
    public string ExpectedStatus { get; }
    
    public InvalidReportStatusException(Guid requestId, string currentStatus, string expectedStatus)
        : base($"Cannot transition report request {requestId} from {currentStatus} to {expectedStatus}")
    {
        RequestId = requestId;
        CurrentStatus = currentStatus;
        ExpectedStatus = expectedStatus;
    }
    
    public InvalidReportStatusException(Guid requestId, string currentStatus, string expectedStatus, Exception innerException)
        : base($"Cannot transition report request {requestId} from {currentStatus} to {expectedStatus}", innerException)
    {
        RequestId = requestId;
        CurrentStatus = currentStatus;
        ExpectedStatus = expectedStatus;
    }
}