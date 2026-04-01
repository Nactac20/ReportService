using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.DataProviders;

public class FakeConversionDataProvider : IConversionDataProvider
{
    private readonly ILogger<FakeConversionDataProvider> _logger;

    public FakeConversionDataProvider(ILogger<FakeConversionDataProvider> logger)
    {
        _logger = logger;
    }

    public Task<ConversionData> GetConversionAsync(
        int productId, 
        DateTime periodFrom, 
        DateTime periodTo, 
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting conversion data for product {ProductId} from {PeriodFrom} to {PeriodTo}", 
            productId, periodFrom, periodTo);

        var random = new Random(productId);
        var views = random.Next(1000, 100000);
        var payments = random.Next(10, views);
        
        var result = new ConversionData(
            productId,
            views,
            payments,
            periodFrom,
            periodTo);
        
        return Task.FromResult(result);
    }
}