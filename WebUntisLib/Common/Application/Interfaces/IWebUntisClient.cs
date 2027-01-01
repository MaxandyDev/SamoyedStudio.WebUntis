using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Application.Interfaces
{
    /// <summary>Settings that all clients of this library have in common.</summary>
    public interface IWebUntisClient
    {
        /// <summary>
        /// Defines what happens when a call fails.
        /// false (default): the error is thrown as an exception.
        /// true: the error is written to the log file and the method returns null, 0 or false, so that the
        /// calling program keeps running. Only a cancellation requested through a CancellationToken is
        /// still reported as <see cref="OperationCanceledException"/>.
        /// </summary>
        bool EnableLogging { get; set; }

        /// <summary>Changes several log settings at once.</summary>
        /// <param name="configure">Receives the current settings to change them.</param>
        void ConfigureLogging(Action<LoggingOptions> configure);

        /// <summary>Sets the path of the log file.</summary>
        /// <param name="path">Path of the log file.</param>
        void SetLogFilePath(string path);

        /// <summary>Sets the minimum level of log entries.</summary>
        /// <param name="level">Entries below this level are not written.</param>
        void SetLogLevel(ELogLevel level);
    }
}
