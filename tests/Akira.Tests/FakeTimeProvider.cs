namespace Vaporsoft.Akira.Tests;

/// <summary>Time that passes only when a test says so.</summary>
internal sealed class FakeTimeProvider : TimeProvider
{
    private readonly List<Timer> _timers = [];
    private TimeSpan _now;

    public int ActiveTimers => _timers.Count;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new Timer(this, () => callback(state), _now + dueTime, period);
        _timers.Add(timer);
        return timer;
    }

    /// <summary>Lets time pass, and runs every timer as often as it is due.</summary>
    public void Advance(TimeSpan time)
    {
        _now += time;
        foreach (var timer in _timers.ToArray())
            timer.RunUntil(_now);
    }

    private sealed class Timer(FakeTimeProvider time, Action tick, TimeSpan due, TimeSpan period) : ITimer
    {
        private TimeSpan _due = due;

        public void RunUntil(TimeSpan now)
        {
            for (; _due <= now; _due += period)
                tick();
        }

        public bool Change(TimeSpan dueTime, TimeSpan period) => throw new NotSupportedException();

        public void Dispose() => time._timers.Remove(this);

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
