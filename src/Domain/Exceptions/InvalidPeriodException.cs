namespace Domain.Exceptions;

public class InvalidPeriodException : DomainException
{
    public DateTime PeriodFrom { get; }
    public DateTime PeriodTo { get; }
    
    public InvalidPeriodException(DateTime periodFrom, DateTime periodTo)
        : base($"Invalid period: From {periodFrom} must be less than To {periodTo}")
    {
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
    }
    
    public InvalidPeriodException(DateTime periodFrom, DateTime periodTo, Exception innerException)
        : base($"Invalid period: From {periodFrom} must be less than To {periodTo}", innerException)
    {
        PeriodFrom = periodFrom;
        PeriodTo = periodTo;
    }
}