namespace WebUntis.Common.Application.Configuration
{
    /// <summary>Optional settings for the connection to the OneRoster and Platform APIs.</summary>
    public sealed class ApiClientOptions
    {
        /// <summary>Time limit per request. Default: 30 seconds.</summary>
        public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Maximum number of requests per second. Default: 40, the limit that Untis sets for all clients of an
        /// application together. Use a lower value if several clients run at the same time.
        /// </summary>
        public int MaxRequestsPerSecond { get; init; } = 40;

        /// <summary>
        /// Handler that sends the requests, e.g. for a proxy or for tests. The caller keeps ownership and disposes it.
        /// Default: a new connection that belongs to the client.
        /// </summary>
        public HttpMessageHandler? MessageHandler { get; init; }
    }
}
