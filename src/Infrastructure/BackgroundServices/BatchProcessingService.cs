using Domain.Interfaces;
using Domain.ValueObjects;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundServices;

public class BatchProcessingService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BatchProcessingService> _logger;
    private readonly BatchProcessingOptions _options;

    public BatchProcessingService(
        IServiceScopeFactory scopeFactory,
        ILogger<BatchProcessingService> logger,
        BatchProcessingOptions options)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Batch processing service started. Batch size: {BatchSize}, Interval: {Interval}s",
            _options.BatchSize, _options.BatchIntervalSeconds);
        
        while (!stoppingToken.IsCancellationRequested)
        {
            var batchId = Guid.NewGuid().ToString();
            
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["BatchId"] = batchId
            }))
            {
                try
                {
                    await ProcessBatchAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in batch processing");
                }
                
                await Task.Delay(TimeSpan.FromSeconds(_options.BatchIntervalSeconds), stoppingToken);
            }
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IReportRepository>();
        var conversionProvider = scope.ServiceProvider.GetRequiredService<IConversionDataProvider>();

        var pendingRequests = await repository.GetPendingBatchAsync(_options.BatchSize, ct);

        if (!pendingRequests.Any())
        {
            return;
        }

        _logger.LogInformation("Processing {Count} pending requests", pendingRequests.Count);

        var groupedRequests = pendingRequests
            .GroupBy(r => new RequestGroupKey(r.ProductId, r.PeriodFrom, r.PeriodTo))
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var group in groupedRequests)
        {
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["ProductId"] = group.Key.ProductId,
                ["PeriodFrom"] = group.Key.PeriodFrom,
                ["PeriodTo"] = group.Key.PeriodTo
            }))
            {
                try
                {
                    var conversionData = await conversionProvider.GetConversionAsync(
                        group.Key.ProductId,
                        group.Key.PeriodFrom,
                        group.Key.PeriodTo,
                        ct);

                    var ratio = conversionData.Views > 0 
                        ? (double)conversionData.Payments / conversionData.Views 
                        : 0;

                    _logger.LogInformation(
                        "Conversion data: {Views} views, {Payments} payments, Ratio: {Ratio:F4}",
                        conversionData.Views, conversionData.Payments, ratio);

                    foreach (var request in group.Value)
                    {
                        var result = new Domain.Entities.ReportResult(
                            request.Id,
                            ratio,
                            conversionData.Payments);
                        
                        request.MarkAsCompleted(result);
                        
                        _logger.LogDebug("Completed request {RequestId}", request.Id);
                    }

                    await repository.UpdateBatchAsync(group.Value, ct);
                    
                    _logger.LogInformation("Processed {Count} requests for product {ProductId}", 
                        group.Value.Count, group.Key.ProductId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process group for product {ProductId}", group.Key.ProductId);

                    foreach (var request in group.Value)
                    {
                        if (request.CanBeRetried())
                        {
                            request.IncrementRetry();
                            _logger.LogWarning("Retrying request {RequestId}, attempt {RetryCount}", 
                                request.Id, request.RetryCount);
                        }
                        else
                        {
                            request.MarkAsFailed(ex.Message);
                            _logger.LogError("Request {RequestId} failed permanently", request.Id);
                        }
                    }

                    await repository.UpdateBatchAsync(group.Value, ct);
                }
            }
        }
    }
}