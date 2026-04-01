namespace Domain.ValueObjects;

public record RequestGroupKey
{
    public int ProductId { get; }
    public DateTime PeriodFrom { get; }
    public DateTime PeriodTo { get; }
    
    public RequestGroupKey(int productId, DateTime periodFrom, DateTime periodTo)
    {
        ProductId = productId;
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
    }
    
    public override string ToString()
    {
        return $"{ProductId}_{PeriodFrom:yyyyMMdd}_{PeriodTo:yyyyMMdd}";
    }
}