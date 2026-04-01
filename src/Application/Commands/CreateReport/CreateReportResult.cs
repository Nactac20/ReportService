using Domain.Enums;

namespace Application.Commands.CreateReport;

public class CreateReportResult
{
    public Guid RequestId { get; set; }
    public ReportStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}