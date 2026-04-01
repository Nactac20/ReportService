using MediatR;

namespace Application.Queries.GetReportResult;

public class GetReportResultQuery : IRequest<ReportResultDto>
{
    public Guid RequestId { get; }
    
    public GetReportResultQuery(Guid requestId)
    {
        RequestId = requestId;
    }
}