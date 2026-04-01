using Domain.Enums;

namespace Application.Queries.GetReportResult;

public class ReportResultDto
{
    public Guid RequestId { get; set; }
    public ReportStatus Status { get; set; }
    public double Ratio { get; set; }
    public int PaymentCount { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? ProcessedAt { get; set; }
}