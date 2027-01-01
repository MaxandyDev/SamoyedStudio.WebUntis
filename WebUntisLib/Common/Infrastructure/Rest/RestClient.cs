using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Connection;
using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>
    /// Default <see cref="IRestClient"/>. Reading requests are repeated if the server is overloaded or rejects the
    /// token. Writing requests are never repeated, because this could execute them twice.
    /// </summary>
    internal sealed class RestClient : IRestClient
    {
        private const int MaximumAttempts = 3;
        private static readonly TimeSpan MaximumRetryDelay = TimeSpan.FromSeconds(30);

        private readonly WebUntisEnvironment _environment;
        private readonly IAccessTokenProvider _tokens;
        private readonly HttpGateway _gateway;
        private readonly TimeProvider _time;

        public RestClient(WebUntisEnvironment environment, IAccessTokenProvider tokens, HttpGateway gateway, TimeProvider time)
        {
            _environment = environment;
            _tokens = tokens;
            _gateway = gateway;
            _time = time;
        }

        public async Task<TResult> SendAsync<TResult>(ApiRequest request, CancellationToken ct)
        {
            string body = await SendCoreAsync(request, ct).ConfigureAwait(false);

            try
            {
                return JsonSerializer.Deserialize<TResult>(body, RestJson.Options)
                       ?? throw new WebUntisSerializationException(request.Name, new InvalidOperationException("Response contains no result."));
            }
            catch (JsonException ex)
            {
                throw new WebUntisSerializationException(request.Name, ex);
            }
        }

        public Task SendAsync(ApiRequest request, CancellationToken ct) => SendCoreAsync(request, ct);

        private async Task<string> SendCoreAsync(ApiRequest request, CancellationToken ct)
        {
            bool canRepeat = request.Method == HttpMethod.Get;
            bool tokenRenewed = false;

            for (int attempt = 1; ; attempt++)
            {
                string token = await _tokens.GetTokenAsync(ct).ConfigureAwait(false);
                HttpReply reply = await _gateway.SendAsync(CreateMessage(request, token), request.Name, ct).ConfigureAwait(false);

                if (reply.IsSuccess)
                    return reply.Body;

                if (reply.Status == HttpStatusCode.Unauthorized)
                {
                    _tokens.Invalidate(token);
                    if (canRepeat && !tokenRenewed)
                    {
                        tokenRenewed = true;
                        continue;
                    }
                }

                TimeSpan delay = reply.RetryAfter ?? TimeSpan.FromSeconds(attempt);
                bool isOverloaded = reply.Status is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable;
                if (!canRepeat || !isOverloaded || attempt >= MaximumAttempts || delay > MaximumRetryDelay)
                    throw ApiErrorReader.Read(request.Name, reply);

                if (delay > TimeSpan.Zero)
                    await Task.Delay(delay, _time, ct).ConfigureAwait(false);
            }
        }

        private HttpRequestMessage CreateMessage(ApiRequest request, string token)
        {
            var message = new HttpRequestMessage(request.Method, request.BuildUri(_environment.BaseUrl));
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (request.Body != null)
            {
                string json = JsonSerializer.Serialize(request.Body, request.Body.GetType(), RestJson.Options);
                message.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return message;
        }
    }
}
