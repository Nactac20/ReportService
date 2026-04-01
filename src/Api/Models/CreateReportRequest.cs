namespace Api.Models;

public class CreateReportRequest
{
    public int ProductId { get; set; }
    public int OrderId { get; set; }
    public DateTime PeriodFrom { get; set; }
    public DateTime PeriodTo { get; set; }
}