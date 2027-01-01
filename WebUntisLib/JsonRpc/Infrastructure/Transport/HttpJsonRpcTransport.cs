using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Application.Interfaces;
using WebUntis.JsonRpc.Domain.Exceptions;
using WebUntis.JsonRpc.Infrastructure.Protocol;

namespace WebUntis.JsonRpc.Infrastructure.Transport
{
    /// <summary>Default <see cref="IJsonRpcTransport"/>: sends the requests over HTTP.</summary>
    public sealed class HttpJsonRpcTransport : IJsonRpcTransport, IDisposable
    {
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

        // Without this setting JToken would turn date-like texts into dates and change their content.
        private static readonly JsonSerializerSettings ResponseSettings = new JsonSerializerSettings
        {
            DateParseHandling = DateParseHandling.None
        };

        private readonly HttpClient _httpClient;
        private readonly string _sessionCookieName;

        // UseCookies = false: the session cookie is set per request. An additional cookie container
        // would send it twice and would keep an old session alive across logins.
        /// <summary>Creates the transport with its own HTTP connection.</summary>
        /// <param name="sessionCookieName">Name of the session cookie.</param>
        /// <param name="timeout">Time limit per request. Default: 30 seconds.</param>
        public HttpJsonRpcTransport(string sessionCookieName = "JSESSIONID", TimeSpan? timeout = null)
            : this(new HttpClientHandler { UseCookies = false }, true, sessionCookieName, timeout)
        {
        }

        /// <summary>
        /// Uses a custom message handler, e.g. for a proxy or for tests. The caller keeps ownership of the
        /// handler and disposes it. Handlers with a cookie container should set UseCookies = false.
        /// </summary>
        /// <param name="handler">Handler that sends the requests.</param>
        /// <param name="sessionCookieName">Name of the session cookie.</param>
        /// <param name="timeout">Time limit per request. Default: 30 seconds.</param>
        public HttpJsonRpcTransport(HttpMessageHandler handler, string sessionCookieName = "JSESSIONID", TimeSpan? timeout = null)
            : this(handler ?? throw new ArgumentNullException(nameof(handler)), false, sessionCookieName, timeout)
        {
        }

        private HttpJsonRpcTransport(HttpMessageHandler handler, bool disposeHandler, string sessionCookieName, TimeSpan? timeout)
        {
            _sessionCookieName = sessionCookieName;
            _httpClient = new HttpClient(handler, disposeHandler)
            {
                Timeout = timeout ?? DefaultTimeout
            };
        }

        /// <inheritdoc/>
        public async Task<TResult> SendAsync<TParams, TResult>(
            string server,
            JsonRpcRequest<TParams> request,
            string sessionId,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(server))
                throw new ArgumentException("Server must not be empty.", nameof(server));

            string json = JsonConvert.SerializeObject(request);

            using (var httpRequest = new HttpRequestMessage(HttpMethod.Post, server))
            {
                httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

                if (!string.IsNullOrEmpty(sessionId))
                    httpRequest.Headers.TryAddWithoutValidation("Cookie", $"{_sessionCookieName}={sessionId}");

                HttpResponseMessage httpResponse;
                try
                {
                    httpResponse = await _httpClient.SendAsync(httpRequest, ct);
                }
                catch (TaskCanceledException) when (!ct.IsCancellationRequested)
                {
                    throw new WebUntisTimeoutException(request.Method, _httpClient.Timeout);
                }
                catch (HttpRequestException ex)
                {
                    throw new WebUntisConnectionException(server, ex, request.Method);
                }

                using (httpResponse)
                {
                    string body = await httpResponse.Content.ReadAsStringAsync(ct);
                    return ReadResult<TResult>(request.Method, request.Id, httpResponse, body);
                }
            }
        }

        private static TResult ReadResult<TResult>(string method, long requestId, HttpResponseMessage httpResponse, string body)
        {
            JsonRpcResponse<JToken> response = null;
            JsonException parseError = null;
            try
            {
                response = JsonConvert.DeserializeObject<JsonRpcResponse<JToken>>(body, ResponseSettings);
            }
            catch (JsonException ex)
            {
                parseError = ex;
            }

            // The JSON-RPC error is the most precise information, regardless of HTTP status and id.
            if (response?.Error != null)
                throw new WebUntisServerException(method, response.Error.Code, response.Error.Message, response.Error.Data);

            if (!httpResponse.IsSuccessStatusCode)
                throw new WebUntisHttpException(method, httpResponse.StatusCode, httpResponse.ReasonPhrase, body);

            if (parseError != null)
                throw new WebUntisSerializationException(method, parseError);

            if (response == null)
                throw new WebUntisSerializationException(method,
                    new InvalidOperationException("Response body was empty or not valid JSON-RPC."));

            if (!IsNull(response.Id) && response.Id.ToString() != requestId.ToString())
                throw new WebUntisSerializationException(method,
                    new InvalidOperationException($"Response id '{response.Id}' does not match request id '{requestId}'."));

            if (IsNull(response.Result))
            {
                // TResult = object marks methods without a result (logout).
                if (typeof(TResult) == typeof(object))
                    return default(TResult);

                throw new WebUntisSerializationException(method,
                    new InvalidOperationException("Response contains neither a result nor an error."));
            }

            try
            {
                return response.Result.ToObject<TResult>(JsonSerializer.Create(ResponseSettings));
            }
            catch (JsonException ex)
            {
                throw new WebUntisSerializationException(method, ex);
            }
        }

        private static bool IsNull(JToken token) => token == null || token.Type == JTokenType.Null;

        /// <summary>Closes the HTTP connection.</summary>
        public void Dispose() => _httpClient.Dispose();
    }
}
