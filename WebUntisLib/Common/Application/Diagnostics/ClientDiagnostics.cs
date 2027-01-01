using System.Runtime.ExceptionServices;
using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Application.Diagnostics
{
    /// <summary>
    /// Logging and error mode of a client. Decides whether an error is thrown or only logged, so that
    /// all clients behave in the same way.
    /// </summary>
    internal sealed class ClientDiagnostics
    {
        private readonly ILogger _logger;
        private readonly LoggingOptions _options = new LoggingOptions();

        public ClientDiagnostics(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _logger.Configure(_options);
        }

        public bool EnableLogging { get; set; }

        public void Configure(Action<LoggingOptions> configure)
        {
            if (configure == null)
                throw new ArgumentNullException(nameof(configure));

            configure(_options);
            _logger.Configure(_options);
        }

        public void LogCall(string message)
        {
            if (EnableLogging)
                _logger.Log(ELogLevel.Info, message);
        }

        /// <summary>A cancellation is a decision of the caller and not an error.</summary>
        public static bool CanHandle(Exception exception) => !(exception is OperationCanceledException);

        /// <summary>Logs the error and returns the default value, or throws it again with its original stack trace.</summary>
        public T Handle<T>(Exception exception)
        {
            if (EnableLogging)
            {
                _logger.Log(ELogLevel.Error, exception.Message, exception);
                return default(T);
            }

            ExceptionDispatchInfo.Capture(exception).Throw();
            return default(T);
        }
    }
}
