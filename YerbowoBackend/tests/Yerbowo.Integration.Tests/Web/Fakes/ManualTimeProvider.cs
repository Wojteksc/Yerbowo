namespace Yerbowo.Integration.Tests.Web.Fakes;

public sealed class ManualTimeProvider : TimeProvider
{
    private readonly object _lock = new();
    private readonly List<ManualTimer> _timers = [];
    private readonly SemaphoreSlim _timerChanged = new(0);
    private DateTimeOffset _utcNow = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private long _nextTimerId;

    public override DateTimeOffset GetUtcNow()
    {
        lock (_lock)
        {
            return _utcNow;
        }
    }

    public override ITimer CreateTimer(
        TimerCallback callback,
        object? state,
        TimeSpan dueTime,
        TimeSpan period)
    {
        var timer = new ManualTimer(this, callback, state, Interlocked.Increment(ref _nextTimerId));

        lock (_lock)
        {
            timer.Configure(dueTime, period, _utcNow);
            _timers.Add(timer);
        }

        _timerChanged.Release();
        return timer;
    }

    public async Task<TimeSpan> WaitForNextTimerAsync(
        TimeSpan maxDueTime,
        CancellationToken cancellationToken = default)
    {
        while (true)
        {
            lock (_lock)
            {
                ManualTimer? timer = FindNextTimerLocked(maxDueTime);
                if (timer is not null)
                {
                    return timer.DueTime;
                }
            }

            await _timerChanged.WaitAsync(cancellationToken);
        }
    }

    public async Task<TimeSpan> AdvanceNextTimerAsync(
        TimeSpan maxDueTime,
        CancellationToken cancellationToken = default)
    {
        while (true)
        {
            TimeSpan firedDueTime;
            List<(TimerCallback Callback, object? State)> callbacks = [];

            lock (_lock)
            {
                ManualTimer? timer = FindNextTimerLocked(maxDueTime);

                if (timer is not null)
                {
                    firedDueTime = timer.DueTime;
                    _utcNow = timer.DueAt;
                    CollectDueCallbacksLocked(callbacks);
                }
                else
                {
                    firedDueTime = default;
                }
            }

            if (firedDueTime != default || callbacks.Count > 0)
            {
                foreach ((TimerCallback callback, object? state) in callbacks)
                {
                    callback(state);
                }

                return firedDueTime;
            }

            await _timerChanged.WaitAsync(cancellationToken);
        }
    }

    public async Task DriveUntilCompletedAsync(
        Task task,
        TimeSpan maxDueTime,
        CancellationToken cancellationToken = default)
    {
        using var driveCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        _ = task.ContinueWith(
            _ =>
            {
                try
                {
                    driveCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                }
            },
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);

        while (!task.IsCompleted)
        {
            try
            {
                await AdvanceNextTimerAsync(maxDueTime, driveCts.Token);
            }
            catch (OperationCanceledException) when (task.IsCompleted)
            {
                break;
            }
        }

        await task;
    }

    private ManualTimer? FindNextTimerLocked(TimeSpan maxDueTime)
        => _timers
            .Where(timer => timer.IsActive && timer.DueTime <= maxDueTime)
            .OrderBy(timer => timer.DueAt)
            .ThenBy(timer => timer.Id)
            .FirstOrDefault();

    private void CollectDueCallbacksLocked(List<(TimerCallback Callback, object? State)> callbacks)
    {
        foreach (ManualTimer timer in _timers
            .Where(timer => timer.IsActive && timer.DueAt <= _utcNow)
            .OrderBy(timer => timer.DueAt)
            .ThenBy(timer => timer.Id)
            .ToList())
        {
            callbacks.Add((timer.Callback, timer.State));
            timer.AdvanceAfterFire();
        }

        _timers.RemoveAll(timer => !timer.IsActive);
    }

    private void SignalTimerChanged() => _timerChanged.Release();

    private sealed class ManualTimer : ITimer
    {
        private readonly ManualTimeProvider _owner;
        private bool _active;
        private bool _disposed;

        public ManualTimer(
            ManualTimeProvider owner,
            TimerCallback callback,
            object? state,
            long id)
        {
            _owner = owner;
            Callback = callback;
            State = state;
            Id = id;
        }

        public TimerCallback Callback { get; }

        public object? State { get; }

        public long Id { get; }

        public TimeSpan DueTime { get; private set; }

        public DateTimeOffset DueAt { get; private set; }

        public TimeSpan Period { get; private set; }

        public bool IsActive => _active && !_disposed;

        public void Configure(TimeSpan dueTime, TimeSpan period, DateTimeOffset now)
        {
            Period = period;

            if (dueTime == Timeout.InfiniteTimeSpan)
            {
                _active = false;
                DueTime = dueTime;
                DueAt = DateTimeOffset.MaxValue;
                return;
            }

            DueTime = dueTime < TimeSpan.Zero ? TimeSpan.Zero : dueTime;
            DueAt = now + DueTime;
            _active = true;
        }

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            lock (_owner._lock)
            {
                if (_disposed)
                {
                    return false;
                }

                Configure(dueTime, period, _owner._utcNow);
            }

            _owner.SignalTimerChanged();
            return true;
        }

        public void AdvanceAfterFire()
        {
            if (Period == Timeout.InfiniteTimeSpan || Period <= TimeSpan.Zero)
            {
                _active = false;
                return;
            }

            DueTime = Period;
            DueAt += Period;
        }

        public void Dispose()
        {
            lock (_owner._lock)
            {
                _disposed = true;
                _active = false;
            }
        }

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
