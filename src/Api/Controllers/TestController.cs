using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Commands.CreateReport;
using Application.Queries.GetReportResult;
using Api.Models;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TestController> _logger;

    public TestController(IMediator mediator, ILogger<TestController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("create")]
    public async Task<ActionResult<CreateReportResponse>> CreateReport([FromBody] CreateReportRequest request)
    {
        try
        {
            var command = new CreateReportCommand(
                request.ProductId,
                request.OrderId,
                request.PeriodFrom,
                request.PeriodTo);

            var result = await _mediator.Send(command);

            return Ok(new CreateReportResponse
            {
                RequestId = result.RequestId,
                Status = result.Status.ToString(),
                Message = result.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating report");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("{requestId}")]
    public async Task<ActionResult<GetReportResultResponse>> GetResult(Guid requestId)
    {
        try
        {
            var query = new GetReportResultQuery(requestId);
            var result = await _mediator.Send(query);

            return Ok(new GetReportResultResponse
            {
                RequestId = result.RequestId,
                Status = result.Status.ToString(),
                Ratio = result.Ratio,
                PaymentCount = result.PaymentCount,
                ErrorMessage = result.ErrorMessage,
                ProcessedAt = result.ProcessedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting result for {RequestId}", requestId);
            return StatusCode(500, new { error = ex.Message });
        }
    }
}