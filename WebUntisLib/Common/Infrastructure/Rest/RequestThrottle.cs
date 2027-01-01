namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>Delays requests so that no more than the permitted number starts within one second.</summary>
    internal sealed class RequestThrottle : IDisposable
    {
        private static readonly TimeSpan Window = TimeSpan.FromSeconds(1);

        private readonly SemaphoreSlim _gate = new(1, 1);
        private readonly Queue<long> _starts = new();
        private readonly int _limit;
        private readonly TimeProvider _time;

        public RequestThrottle(int limit, TimeProvider time)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
            _limit = limit;
            _time = time;
        }

        public async Task WaitAsync(CancellationToken ct)
        {
            await _gate.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                if (_starts.Count == _limit)
                {
                    TimeSpan remaining = Window - _time.GetElapsedTime(_starts.Peek());
                    if (remaining > TimeSpan.Zero)
                        await Task.Delay(remaining, _time, ct).ConfigureAwait(false);
                    _starts.Dequeue();
                }

                _starts.Enqueue(_time.GetTimestamp());
            }
            finally
            {
                _gate.Release();
            }
        }

        public void Dispose() => _gate.Dispose();
    }
}
