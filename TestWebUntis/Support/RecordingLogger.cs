using WebUntis.Application.Configuration;
using WebUntis.Application.Interfaces;
using WebUntis.Domain.Enums;

namespace WebUntis.Tests.Support
{
    public sealed record LogEntry(ELogLevel Level, string Message, Exception Exception);

    public sealed class RecordingLogger : ILogger
    {
        public LoggingOptions Options { get; private set; }
        public List<LogEntry> Entries { get; } = new();

        public void Configure(LoggingOptions options) => Options = options;

        public void Log(ELogLevel level, string message, Exception exception = null)
            => Entries.Add(new LogEntry(level, message, exception));
    }
}
