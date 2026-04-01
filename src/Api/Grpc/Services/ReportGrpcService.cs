using Grpc.Core;
using MediatR;
using Application.Commands.CreateReport;
using Application.Queries.GetReportResult;
using Api.Grpc.Protos;
using Google.Protobuf.WellKnownTypes;

namespace Api.Grpc.Services;

public class ReportGrpcService : ReportService.ReportServiceBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReportGrpcService> _logger;

    public ReportGrpcService(IMediator mediator, ILogger<ReportGrpcService> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task<CreateReportResponse> CreateReport(
        CreateReportRequest request,
        ServerCallContext context)
    {
        try
        {
            var command = new CreateReportCommand(
                request.ProductId,
                request.OrderId,
                request.PeriodFrom.ToDateTime(),
                request.PeriodTo.ToDateTime());

            var result = await _mediator.Send(command, context.CancellationToken);

            return new CreateReportResponse
            {
                RequestId = result.RequestId.ToString(),
                Status = (ReportStatus)result.Status,
                Message = result.Message
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating report");
            return new CreateReportResponse
            {
                Status = ReportStatus.Failed,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    public override async Task<GetReportResultResponse> GetReportResult(
        GetReportResultRequest request,
        ServerCallContext context)
    {
        try
        {
            if (!Guid.TryParse(request.RequestId, out var requestId))
            {
                return new GetReportResultResponse
                {
                    Status = ReportStatus.Failed,
                    ErrorMessage = "Invalid request ID format"
                };
            }

            var query = new GetReportResultQuery(requestId);
            var result = await _mediator.Send(query, context.CancellationToken);

            var response = new GetReportResultResponse
            {
                Status = (ReportStatus)result.Status,
                Ratio = result.Ratio,
                PaymentCount = result.PaymentCount,
                ErrorMessage = result.ErrorMessage
            };

            if (result.ProcessedAt.HasValue)
            {
                response.ProcessedAt = Timestamp.FromDateTime(result.ProcessedAt.Value.ToUniversalTime());
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting report result for {RequestId}", request.RequestId);
            return new GetReportResultResponse
            {
                Status = ReportStatus.Failed,
                ErrorMessage = $"Error: {ex.Message}"
            };
        }
    }
}