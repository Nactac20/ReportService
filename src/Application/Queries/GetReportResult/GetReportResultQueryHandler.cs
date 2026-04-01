using Domain.Interfaces;
using MediatR;

namespace Application.Queries.GetReportResult;

public class GetReportResultQueryHandler : IRequestHandler<GetReportResultQuery, ReportResultDto>
{
    private readonly IReportRepository _repository;
    
    public GetReportResultQueryHandler(IReportRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<ReportResultDto> Handle(GetReportResultQuery request, CancellationToken cancellationToken)
    {
        var reportRequest = await _repository.GetByIdAsync(request.RequestId, cancellationToken);
        
        if (reportRequest == null)
        {
            return new ReportResultDto
            {
                RequestId = request.RequestId,
                Status = Domain.Enums.ReportStatus.Failed,
                ErrorMessage = "Report request not found"
            };
        }
        
        var result = new ReportResultDto
        {
            RequestId = reportRequest.Id,
            Status = reportRequest.Status,
            ErrorMessage = reportRequest.ErrorMessage,
            ProcessedAt = reportRequest.ProcessedAt
        };
        
        if (reportRequest.Result != null)
        {
            result.Ratio = reportRequest.Result.Ratio;
            result.PaymentCount = reportRequest.Result.PaymentCount;
        }
        
        return result;
    }
}