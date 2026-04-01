using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class ReportRequest
{
    public Guid Id { get; private set; }
    public int ProductId { get; private set; }
    public int OrderId { get; private set; }
    public DateTime PeriodFrom { get; private set; }
    public DateTime PeriodTo { get; private set; }
    public ReportStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public int RetryCount { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    public ReportResult? Result { get; private set; }
    
    private ReportRequest() { }
    
    public ReportRequest(int productId, int orderId, DateTime periodFrom, DateTime periodTo)
    {
        if (periodFrom >= periodTo)
        {
            throw new InvalidPeriodException(periodFrom, periodTo);
        }
        
        Id = Guid.NewGuid();
        ProductId = productId;
        OrderId = orderId;
        PeriodFrom = DateTime.SpecifyKind(periodFrom, DateTimeKind.Utc);
        PeriodTo = DateTime.SpecifyKind(periodTo, DateTimeKind.Utc);
        Status = ReportStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        RetryCount = 0;
    }
    
    public void MarkAsProcessing()
    {
        if (Status != ReportStatus.Pending)
        {
            throw new InvalidReportStatusException(Id, Status.ToString(), ReportStatus.Processing.ToString());
        }
        
        Status = ReportStatus.Processing;
    }
    
    public void MarkAsCompleted(ReportResult result)
    {
        if (Status != ReportStatus.Processing)
        {
            throw new InvalidReportStatusException(Id, Status.ToString(), ReportStatus.Completed.ToString());
        }
        
        if (result == null)
        {
            throw new ArgumentNullException(nameof(result), "Result cannot be null when completing report");
        }
        
        Status = ReportStatus.Completed;
        Result = result;
        ProcessedAt = DateTime.UtcNow;
    }
    
    public void MarkAsFailed(string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            throw new ArgumentException("Error message cannot be empty", nameof(error));
        }
        
        Status = ReportStatus.Failed;
        ErrorMessage = error;
        ProcessedAt = DateTime.UtcNow;
    }
    
    public void IncrementRetry()
    {
        const int maxRetryCount = 3;
        
        if (RetryCount >= maxRetryCount)
        {
            throw new MaxRetryCountExceededException(Id, RetryCount, maxRetryCount);
        }
        
        RetryCount++;
        Status = ReportStatus.Pending;
        ProcessedAt = null;
        ErrorMessage = null;
    }
    
    public bool CanBeRetried()
    {
        return RetryCount < 3;
    }
}