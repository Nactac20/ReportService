namespace Infrastructure.BackgroundServices;

public class BatchProcessingOptions
{
    public int BatchSize { get; set; } = 100;
    public int BatchIntervalSeconds { get; set; } = 5;
    public int MaxRetryCount { get; set; } = 3;
}