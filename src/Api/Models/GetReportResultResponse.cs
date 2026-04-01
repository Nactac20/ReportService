namespace Api.Models;

public class GetReportResultResponse
{
    public Guid RequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public double Ratio { get; set; }
    public int PaymentCount { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? ProcessedAt { get; set; }
}