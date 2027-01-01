using System.Net;
using System.Text;

namespace WebUntis.Tests.Common.Support
{
    public sealed record ApiCall(HttpMethod Method, string Url, string Authorization, string ContentType, string Body);

    /// <summary>
    /// Replaces the gateway of the OneRoster and Platform APIs. Token requests succeed with token-1, token-2, ...
    /// Other requests receive the queued responses; the last one is repeated.
    /// </summary>
    public sealed class FakeApiServer : HttpMessageHandler
    {
        private readonly object _lock = new();
        private readonly Queue<Func<HttpResponseMessage>> _responses = new();
        private Func<HttpResponseMessage> _last = () => Create("{}", HttpStatusCode.OK);

        public List<ApiCall> TokenCalls { get; } = new();
        public List<ApiCall> Calls { get; } = new();
        public ApiCall LastCall => Calls[^1];

        public string TokenBody { get; set; }
        public HttpStatusCode TokenStatus { get; set; } = HttpStatusCode.OK;
        public Exception Exception { get; set; }
        public bool NeverAnswer { get; set; }
        public TimeSpan TokenDelay { get; set; }

        public FakeApiServer Respond(string body, HttpStatusCode status = HttpStatusCode.OK, string retryAfter = null)
        {
            _responses.Enqueue(() =>
            {
                HttpResponseMessage response = Create(body, status);
                if (retryAfter != null) response.Headers.TryAddWithoutValidation("Retry-After", retryAfter);
                return response;
            });
            return this;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var call = new ApiCall(request.Method, request.RequestUri.AbsoluteUri, request.Headers.Authorization?.ToString(),
                request.Content?.Headers.ContentType?.MediaType, request.Content == null ? null : await request.Content.ReadAsStringAsync(ct));

            if (call.Url.Contains("/api/sso/"))
            {
                int number;
                lock (_lock) { TokenCalls.Add(call); number = TokenCalls.Count; }
                if (TokenDelay > TimeSpan.Zero) await Task.Delay(TokenDelay, ct);
                return Create(TokenBody ?? $$"""{"access_token":"token-{{number}}","expires_in":180,"token_type":"Bearer"}""", TokenStatus);
            }

            lock (_lock) Calls.Add(call);
            if (Exception != null) throw Exception;
            if (NeverAnswer) await Task.Delay(Timeout.Infinite, ct);
            lock (_lock)
            {
                if (_responses.Count > 0) _last = _responses.Dequeue();
                return _last();
            }
        }

        private static HttpResponseMessage Create(string body, HttpStatusCode status)
            => new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }
}
