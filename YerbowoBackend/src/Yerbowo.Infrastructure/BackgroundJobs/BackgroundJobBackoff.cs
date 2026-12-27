namespace Yerbowo.Infrastructure.BackgroundJobs;

internal static class BackgroundJobBackoff
{
    private const double JitterFactor = 0.2;

    public static TimeSpan GetDelay(int attempt, TimeSpan baseDelay, TimeSpan maxDelay)
        => GetDelay(attempt, baseDelay, maxDelay, Random.Shared.NextDouble());

    internal static TimeSpan GetDelay(int attempt, TimeSpan baseDelay, TimeSpan maxDelay, double randomValue)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(attempt, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(randomValue, 0d);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(randomValue, 1d);

        double exponentialDelayMs = baseDelay.TotalMilliseconds * Math.Pow(2, attempt - 1);
        double cappedDelayMs = Math.Min(exponentialDelayMs, maxDelay.TotalMilliseconds);
        double minDelayMs = cappedDelayMs * (1 - JitterFactor);
        double delayMs = minDelayMs + (cappedDelayMs - minDelayMs) * randomValue;

        return TimeSpan.FromMilliseconds(delayMs);
    }
}
