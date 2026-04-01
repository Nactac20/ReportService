using System.Text.Json;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace Api.Middleware;

public class DomainExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<DomainExceptionHandlerMiddleware> _logger;

    public DomainExceptionHandlerMiddleware(RequestDelegate next, ILogger<DomainExceptionHandlerMiddleware> logger)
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
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain exception occurred");
            
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            
            var response = new
            {
                error = ex.Message,
                type = ex.GetType().Name,
                requestId = ex is InvalidReportStatusException statusEx ? statusEx.RequestId.ToString() : null,
                currentStatus = ex is InvalidReportStatusException statusEx2 ? statusEx2.CurrentStatus : null,
                expectedStatus = ex is InvalidReportStatusException statusEx3 ? statusEx3.ExpectedStatus : null
            };
            
            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}