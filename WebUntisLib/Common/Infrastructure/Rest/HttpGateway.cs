using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>Sends single HTTP requests and translates connection problems into exceptions of this library.</summary>
    internal sealed class HttpGateway : IDisposable
    {
        private readonly HttpClient _http;
        private readonly RequestThrottle _throttle;
        private readonly TimeProvider _time;

        public HttpGateway(HttpClient http, RequestThrottle throttle, TimeProvider time)
        {
            _http = http;
            _throttle = throttle;
            _time = time;
        }

        /// <summary>Sends the request and disposes it. The name identifies the API method in error messages.</summary>
        public async Task<HttpReply> SendAsync(HttpRequestMessage request, string name, CancellationToken ct)
        {
            using (request)
            {
                await _throttle.WaitAsync(ct).ConfigureAwait(false);

                try
                {
                    using HttpResponseMessage response = await _http.SendAsync(request, ct).ConfigureAwait(false);
                    string body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                    return new HttpReply(response.StatusCode, response.ReasonPhrase ?? "", body, GetRetryAfter(response));
                }
                catch (TaskCanceledException) when (!ct.IsCancellationRequested)
                {
                    throw new WebUntisTimeoutException(name, _http.Timeout);
                }
                catch (HttpRequestException ex)
                {
                    throw new WebUntisConnectionException(request.RequestUri!.GetLeftPart(UriPartial.Path), ex, name);
                }
            }
        }

        private TimeSpan? GetRetryAfter(HttpResponseMessage response)
        {
            var header = response.Headers.RetryAfter;
            return header?.Delta ?? (header?.Date is { } date ? date - _time.GetUtcNow() : null);
        }

        public void Dispose()
        {
            _http.Dispose();
            _throttle.Dispose();
        }
    }
}
