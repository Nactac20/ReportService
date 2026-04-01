using MediatR;

namespace Application.Commands.CreateReport;

public class CreateReportCommand : IRequest<CreateReportResult>
{
    public int ProductId { get; }
    public int OrderId { get; }
    public DateTime PeriodFrom { get; }
    public DateTime PeriodTo { get; }
    
    public CreateReportCommand(int productId, int orderId, DateTime periodFrom, DateTime periodTo)
    {
        ProductId = productId;
        OrderId = orderId;
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
    }
}