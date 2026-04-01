using System.Text.Json;
using Application.Exceptions;
using Domain.Exceptions;
using Infrastructure.Exceptions;
using Microsoft.AspNetCore.Http;

namespace Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";
        
        object errorResponse;
        
        switch (exception)
        {
            case InvalidPeriodException ex:
                response.StatusCode = StatusCodes.Status400BadRequest;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "InvalidPeriod",
                    periodFrom = ex.PeriodFrom,
                    periodTo = ex.PeriodTo
                };
                _logger.LogWarning(ex, "Invalid period");
                break;
                
            case InvalidReportStatusException ex:
                response.StatusCode = StatusCodes.Status400BadRequest;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "InvalidReportStatus",
                    requestId = ex.RequestId,
                    currentStatus = ex.CurrentStatus,
                    expectedStatus = ex.ExpectedStatus
                };
                _logger.LogWarning(ex, "Invalid report status transition");
                break;
                
            case MaxRetryCountExceededException ex:
                response.StatusCode = StatusCodes.Status409Conflict;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "MaxRetryExceeded",
                    requestId = ex.RequestId,
                    retryCount = ex.RetryCount,
                    maxRetryCount = ex.MaxRetryCount
                };
                _logger.LogWarning(ex, "Max retry exceeded");
                break;
                
            case ReportNotFoundException ex:
                response.StatusCode = StatusCodes.Status404NotFound;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "NotFound",
                    requestId = ex.RequestId
                };
                _logger.LogInformation(ex, "Report not found");
                break;
            
            case AppValidationException ex:
                response.StatusCode = StatusCodes.Status400BadRequest;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "ValidationError",
                    errors = ex.Errors
                };
                _logger.LogWarning(ex, "Validation failed");
                break;
                
            case NotFoundException ex:
                response.StatusCode = StatusCodes.Status404NotFound;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "NotFound",
                    entity = ex.EntityName,
                    id = ex.EntityId
                };
                _logger.LogInformation(ex, "Entity not found");
                break;
            
            case MessageBusException ex:
                response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "MessageBusError",
                    queue = ex.QueueName
                };
                _logger.LogError(ex, "Message bus error");
                break;
                
            case DatabaseException ex:
                response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                errorResponse = new
                {
                    error = ex.Message,
                    type = "DatabaseError",
                    operation = ex.Operation
                };
                _logger.LogError(ex, "Database error");
                break;
            
            case FluentValidation.ValidationException ex:
                response.StatusCode = StatusCodes.Status400BadRequest;
                var errors = ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray());
                errorResponse = new
                {
                    error = "Validation failed",
                    type = "FluentValidationError",
                    errors = errors
                };
                _logger.LogWarning(ex, "Fluent validation failed");
                break;
            
            default:
                response.StatusCode = StatusCodes.Status500InternalServerError;
                errorResponse = new
                {
                    error = "An unexpected error occurred",
                    type = "InternalServerError",
                    requestId = context.TraceIdentifier
                };
                _logger.LogError(exception, "Unhandled exception");
                break;
        }
        
        var json = JsonSerializer.Serialize(errorResponse);
        await response.WriteAsync(json);
    }
}