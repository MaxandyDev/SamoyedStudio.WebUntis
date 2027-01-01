using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Tests.Common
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
