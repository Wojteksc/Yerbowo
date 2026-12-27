namespace Yerbowo.Integration.Tests.Web.Fakes;

public sealed class ImmediateTimeProvider : TimeProvider
{
    public override ITimer CreateTimer(
        TimerCallback callback,
        object? state,
        TimeSpan dueTime,
        TimeSpan period)
    {
        callback(state);
        return NoopTimer.Instance;
    }

    private sealed class NoopTimer : ITimer
    {
        public static readonly NoopTimer Instance = new();

        public bool Change(TimeSpan dueTime, TimeSpan period) => true;

        public void Dispose()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
