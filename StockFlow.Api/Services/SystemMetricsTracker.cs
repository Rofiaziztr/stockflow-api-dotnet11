namespace StockFlow.Api.Services;

public class SystemMetricsTracker
{
    private int _totalOrdersProcessed;
    private readonly DateTime _startedAt = DateTime.UtcNow;

    public void IncrementOrdersProcessed() => Interlocked.Increment(ref _totalOrdersProcessed);

    public object GetStats() => new
    {
        ServiceStartedAtUtc = _startedAt,
        TotalOrdersProcessedInSession = _totalOrdersProcessed
    };
}