using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Connection;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>Creates and owns all parts that are necessary to access the OneRoster and Platform APIs.</summary>
    internal sealed class ApiConnection : IDisposable
    {
        private readonly HttpGateway _gateway;
        private readonly ClientCredentialsTokenProvider _tokens;

        public IRestClient Rest { get; }

        public ApiConnection(WebUntisEnvironment environment, ApiCredentials credentials, ApiClientOptions? options = null, TimeProvider? time = null)
        {
            ArgumentNullException.ThrowIfNull(environment);
            ArgumentNullException.ThrowIfNull(credentials);
            options ??= new ApiClientOptions();
            time ??= TimeProvider.System;

            var throttle = new RequestThrottle(options.MaxRequestsPerSecond, time);

            // Redirects are not followed: they could forward a request to another address.
            HttpClient http = options.MessageHandler == null
                ? new HttpClient(new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false }, true)
                : new HttpClient(options.MessageHandler, false);
            http.Timeout = options.Timeout;

            _gateway = new HttpGateway(http, throttle, time);
            _tokens = new ClientCredentialsTokenProvider(environment, credentials, _gateway, time);
            Rest = new RestClient(environment, _tokens, _gateway, time);
        }

        public void Dispose()
        {
            _tokens.Dispose();
            _gateway.Dispose();
        }
    }
}
