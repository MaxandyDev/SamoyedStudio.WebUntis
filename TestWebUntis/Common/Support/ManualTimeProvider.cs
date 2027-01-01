namespace WebUntis.Tests.Common.Support
{
    /// <summary>Clock for tests. A delay ends immediately and moves the clock forward by its duration.</summary>
    public sealed class ManualTimeProvider : TimeProvider
    {
        private readonly object _lock = new();
        private DateTimeOffset _now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public List<TimeSpan> Delays { get; } = new();

        public override DateTimeOffset GetUtcNow() { lock (_lock) return _now; }
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => GetUtcNow().Ticks;

        public void Advance(TimeSpan duration) { lock (_lock) _now += duration; }

        public override ITimer CreateTimer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period)
        {
            if (dueTime > TimeSpan.Zero)
            {
                lock (_lock) Delays.Add(dueTime);
                Advance(dueTime);
                ThreadPool.QueueUserWorkItem(_ => callback(state));
            }
            return new NoTimer();
        }

        private sealed class NoTimer : ITimer
        {
            public bool Change(TimeSpan dueTime, TimeSpan period) => true;
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }
}
