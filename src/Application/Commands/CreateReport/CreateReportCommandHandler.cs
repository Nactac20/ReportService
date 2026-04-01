using Application.Exceptions;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Commands.CreateReport;

public class CreateReportCommandHandler : IRequestHandler<CreateReportCommand, CreateReportResult>
{
    private readonly IReportRepository _repository;
    private readonly ILogger<CreateReportCommandHandler> _logger;

    public CreateReportCommandHandler(
        IReportRepository repository,
        ILogger<CreateReportCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<CreateReportResult> Handle(CreateReportCommand request, CancellationToken cancellationToken)
    {
        if (request.ProductId <= 0)
        {
            throw new AppValidationException("ProductId", "Product ID must be greater than 0");
        }
        
        if (request.OrderId <= 0)
        {
            throw new AppValidationException("OrderId", "Order ID must be greater than 0");
        }
        
        if (request.PeriodFrom >= request.PeriodTo)
        {
            throw new AppValidationException("Period", "PeriodFrom must be less than PeriodTo");
        }
        
        var reportRequest = new ReportRequest(
            request.ProductId,
            request.OrderId,
            request.PeriodFrom,
            request.PeriodTo);
        
        await _repository.CreateAsync(reportRequest, cancellationToken);
        
        _logger.LogInformation("Created report request {RequestId} for product {ProductId}", 
            reportRequest.Id, reportRequest.ProductId);
        
        return new CreateReportResult
        {
            RequestId = reportRequest.Id,
            Status = reportRequest.Status,
            Message = "Report request created successfully"
        };
    }
}