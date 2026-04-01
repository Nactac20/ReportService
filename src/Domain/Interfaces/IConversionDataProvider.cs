namespace Domain.Interfaces;

public interface IConversionDataProvider
{
    Task<ConversionData> GetConversionAsync(
        int productId, 
        DateTime periodFrom, 
        DateTime periodTo, 
        CancellationToken cancellationToken = default);
}

public record ConversionData(int ProductId, int Views, int Payments, DateTime PeriodFrom, DateTime PeriodTo);