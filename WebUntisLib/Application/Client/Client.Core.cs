using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using WebUntis.Application.Configuration;
using WebUntis.Application.Interfaces;
using WebUntis.Application.Session;
using WebUntis.Domain.Enums;
using WebUntis.Domain.Exceptions;
using WebUntis.Infrastructure.Transport;
using WebUntis.Infrastructure.Protocol;
using WebUntis.Infrastructure.Logging;

namespace WebUntis.Application.Client
{
    /// <summary>
    /// Client for the classic WebUntis JSON-RPC API. Create one instance per user account, call
    /// <see cref="StartSessionAsync"/> first and <see cref="LogoutSessionAsync"/> when you are done.
    /// </summary>
    /// <example>
    /// <code>
    /// await using var client = new WebUntisClient("school.webuntis.com", "my-school");
    /// await client.StartSessionAsync("user", "password", "MyApp");
    /// var teachers = await client.GetTeachersAsync();
    /// await client.LogoutSessionAsync();
    /// </code>
    /// </example>
    public sealed partial class WebUntisClient : IClient, IDisposable, IAsyncDisposable
    {
        // "not authenticated": the session is unknown or expired. The code is not part of the
        // official API documentation, but it is what WebUntis servers return.
        private const int NotAuthenticatedErrorCode = -8520;

        private readonly ILogger _logger;
        private readonly IWebUntisTransport _transport;
        private readonly ISession _session;
        private readonly LoggingOptions _loggingOptions = new LoggingOptions();
        private long _requestId;
        private string _server;
        private string _school;

        /// <inheritdoc/>
        public bool EnableLogging { get; set; } = false;

        /// <inheritdoc/>
        public string Server
        {
            get => _server;
            set => _server = BuildRequestUrl(value, _school);
        }

        /// <inheritdoc/>
        public string School
        {
            get => _school;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("School must not be empty.", nameof(value));

                _server = BuildRequestUrl(_server, value);
                _school = value;
            }
        }

        /// <summary>Creates a client with HTTP transport, in-memory session and file logger.</summary>
        /// <param name="server">Host name or URL of the server, e.g. "school.webuntis.com".</param>
        /// <param name="school">School name as in the ?school= parameter of the WebUntis URL.</param>
        /// <exception cref="ArgumentException">The server or the school is empty or invalid.</exception>
        public WebUntisClient(string server, string school)
            : this(server, school, new HttpWebUntisTransport(), new InMemorySession(), new Logger())
        {
        }

        /// <summary>Creates a client with custom components, e.g. for tests or your own logging.</summary>
        /// <param name="server">Host name or URL of the server, e.g. "school.webuntis.com".</param>
        /// <param name="school">School name as in the ?school= parameter of the WebUntis URL.</param>
        /// <param name="transport">Sends the requests. It is disposed together with the client.</param>
        /// <param name="session">Stores the session.</param>
        /// <param name="logger">Receives the log entries.</param>
        /// <exception cref="ArgumentException">The server or the school is empty or invalid, or a component is null.</exception>
        public WebUntisClient(string server, string school, IWebUntisTransport transport, ISession session, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(server))
                throw new ArgumentException("Server must not be empty.", nameof(server));

            if (string.IsNullOrWhiteSpace(school))
                throw new ArgumentException("School must not be empty.", nameof(school));

            _school = school;
            _server = BuildRequestUrl(server, school);
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _logger.Configure(_loggingOptions);
        }

        /// <inheritdoc/>
        public void ConfigureLogging(Action<LoggingOptions> configure)
        {
            if (configure == null)
                throw new ArgumentNullException(nameof(configure));

            configure(_loggingOptions);
            _logger.Configure(_loggingOptions);
        }

        /// <inheritdoc/>
        public void SetLogFilePath(string path)
        {
            _loggingOptions.FilePath = path;
            _logger.Configure(_loggingOptions);
        }

        /// <inheritdoc/>
        public void SetLogLevel(ELogLevel level)
        {
            _loggingOptions.MinimumLevel = level;
            _logger.Configure(_loggingOptions);
        }

        private async Task<TResult> ExecuteAsync<TParams, TResult>(string infoLogMessage,
            string method, TParams parameters, bool requiresSession, CancellationToken ct)
        {
            if (requiresSession && !_session.IsAuthenticated)
                throw new WebUntisNotAuthenticatedException(method);

            if (EnableLogging)
                _logger.Log(ELogLevel.Info, infoLogMessage);

            var request = new WebUntisRequest<TParams>
            {
                Id = Interlocked.Increment(ref _requestId),
                Method = method,
                Params = parameters
            };

            string sessionId = requiresSession ? _session.SessionId : null;

            try
            {
                return await _transport.SendAsync<TParams, TResult>(_server, request, sessionId, ct);
            }
            catch (WebUntisServerException ex) when (ex.ErrorCode == NotAuthenticatedErrorCode)
            {
                // Do not discard a newer session that was started while this request was running.
                if (requiresSession && _session.SessionId == sessionId)
                    _session.Clear();

                throw;
            }
        }

        private static List<TEntity> MapList<TDto, TEntity>(string method, List<TDto> dtos, Converter<TDto, TEntity> map)
            => MapResult(method, dtos, list => list.ConvertAll(map));

        /// <summary>
        /// Converts a response into an entity. Invalid server data (e.g. an impossible date) is
        /// reported as WebUntisSerializationException like any other unreadable response.
        /// </summary>
        private static TEntity MapResult<TDto, TEntity>(string method, TDto dto, Func<TDto, TEntity> map)
        {
            if (dto == null)
                throw new WebUntisSerializationException(method,
                    new InvalidOperationException("Response contains no result."));

            try
            {
                return map(dto);
            }
            catch (Exception ex) when (!(ex is WebUntisException))
            {
                throw new WebUntisSerializationException(method, ex);
            }
        }

        private static bool CanHandle(Exception exception) => !(exception is OperationCanceledException);

        private T HandleError<T>(Exception exception)
        {
            if (EnableLogging)
            {
                _logger.Log(ELogLevel.Error, exception.Message, exception);
                return default(T);
            }

            // Unlike "throw exception" this keeps the original stack trace.
            ExceptionDispatchInfo.Capture(exception).Throw();
            return default(T);
        }

        private static string BuildRequestUrl(string rawServer, string school)
        {
            if (string.IsNullOrWhiteSpace(rawServer))
                throw new ArgumentException("Server must not be empty.", nameof(rawServer));

            string withScheme = rawServer.Trim();
            if (!withScheme.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                && !withScheme.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                withScheme = "https://" + withScheme;
            }

            if (!Uri.TryCreate(withScheme, UriKind.Absolute, out var uri))
                throw new ArgumentException($"'{rawServer}' is not a valid server address.", nameof(rawServer));

            string path = uri.AbsolutePath.TrimEnd('/');
            if (path.Length == 0)
                path = "/WebUntis/jsonrpc.do";
            else if (path.EndsWith("/WebUntis", StringComparison.OrdinalIgnoreCase))
                path += "/jsonrpc.do";

            string baseUrl = $"{uri.Scheme}://{uri.Authority}{path}";
            return $"{baseUrl}?school={Uri.EscapeDataString(school)}";
        }

        /// <summary>Releases the transport. Does not log out; call <see cref="LogoutSessionAsync"/> before.</summary>
        public void Dispose() => (_transport as IDisposable)?.Dispose();

        /// <summary>Releases the transport. Does not log out; call <see cref="LogoutSessionAsync"/> before.</summary>
        /// <returns>Completes when the transport is released.</returns>
        public async ValueTask DisposeAsync()
        {
            if (_transport is IAsyncDisposable asyncDisposable)
                await asyncDisposable.DisposeAsync();
            else
                Dispose();
        }
    }
}
