using System;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Application.Interfaces
{
    /// <summary>Receives the log entries of the client. Implement it to forward them to your own logging framework.</summary>
    public interface ILogger
    {
        /// <summary>Applies the settings. Called when the client is created and after every change.</summary>
        /// <param name="options">Current settings.</param>
        void Configure(LoggingOptions options);
        /// <summary>Writes one entry.</summary>
        /// <param name="level">Severity.</param>
        /// <param name="message">Text of the entry.</param>
        /// <param name="exception">Error that is logged, or null.</param>
        void Log(ELogLevel level, string message, Exception exception = null);
    }
}
