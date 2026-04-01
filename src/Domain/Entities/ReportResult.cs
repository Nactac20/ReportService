namespace Domain.Entities;

public class ReportResult
{
    public Guid RequestId { get; private set; }
    public double Ratio { get; private set; }
    public int PaymentCount { get; private set; }
    public DateTime CalculatedAt { get; private set; }
    
    public ReportRequest? Request { get; private set; }
    
    private ReportResult() { }
    
    public ReportResult(Guid requestId, double ratio, int paymentCount)
    {
        RequestId = requestId;
        Ratio = ratio;
        PaymentCount = paymentCount;
        CalculatedAt = DateTime.UtcNow;
    }
}