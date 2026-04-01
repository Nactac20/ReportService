namespace Infrastructure.MessageBus.Models;

public class ReportRequestMessage
{
    public Guid RequestId { get; set; }
    public int ProductId { get; set; }
    public int OrderId { get; set; }
    public DateTime PeriodFrom { get; set; }
    public DateTime PeriodTo { get; set; }
    public DateTime CreatedAt { get; set; }
}