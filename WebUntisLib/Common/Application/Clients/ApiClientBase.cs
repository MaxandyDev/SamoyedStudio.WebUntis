using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Connection;
using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Infrastructure.Logging;
using WebUntis.Common.Infrastructure.Rest;

namespace WebUntis.Common.Application.Clients
{
    /// <summary>
    /// Common part of the OneRoster and Platform clients: connection, access token and logging.
    /// A client can be used by several threads at the same time. Create it once and reuse it.
    /// </summary>
    public abstract class ApiClientBase : IWebUntisClient, IDisposable
    {
        private readonly ApiConnection _connection;
        private readonly ClientDiagnostics _diagnostics;

        private protected IRestClient Rest => _connection.Rest;
        private protected ApiExecutor Executor { get; }

        private protected ApiClientBase(WebUntisEnvironment environment, ApiCredentials credentials, ApiClientOptions? options, ILogger? logger)
        {
            _diagnostics = new ClientDiagnostics(logger ?? new Logger());
            Executor = new ApiExecutor(_diagnostics);
            _connection = new ApiConnection(environment, credentials, options);
        }

        /// <inheritdoc/>
        public bool EnableLogging
        {
            get => _diagnostics.EnableLogging;
            set => _diagnostics.EnableLogging = value;
        }

        /// <inheritdoc/>
        public void ConfigureLogging(Action<LoggingOptions> configure) => _diagnostics.Configure(configure);

        /// <inheritdoc/>
        public void SetLogFilePath(string path) => _diagnostics.Configure(o => o.FilePath = path);

        /// <inheritdoc/>
        public void SetLogLevel(ELogLevel level) => _diagnostics.Configure(o => o.MinimumLevel = level);

        /// <summary>Closes the connection.</summary>
        public void Dispose()
        {
            _connection.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
