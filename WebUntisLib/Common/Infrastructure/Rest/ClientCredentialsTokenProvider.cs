using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Connection;
using WebUntis.Common.Domain.Exceptions;

namespace WebUntis.Common.Infrastructure.Rest
{
    /// <summary>
    /// Requests access tokens with the OAuth client credentials grant and reuses them until shortly before they expire.
    /// </summary>
    internal sealed class ClientCredentialsTokenProvider : IAccessTokenProvider, IDisposable
    {
        private const string Name = "token";
        private static readonly TimeSpan MaximumSafetyMargin = TimeSpan.FromSeconds(30);

        // Used only if the server does not send expires_in. Untis documents three minutes.
        private const int FallbackLifetimeSeconds = 60;

        private readonly SemaphoreSlim _gate = new(1, 1);
        private readonly WebUntisEnvironment _environment;
        private readonly ApiCredentials _credentials;
        private readonly HttpGateway _gateway;
        private readonly TimeProvider _time;
        private volatile AccessToken? _current;

        public ClientCredentialsTokenProvider(WebUntisEnvironment environment, ApiCredentials credentials, HttpGateway gateway, TimeProvider time)
        {
            _environment = environment;
            _credentials = credentials;
            _gateway = gateway;
            _time = time;
        }

        public async Task<string> GetTokenAsync(CancellationToken ct)
        {
            if (TryGetValid(out string? token))
                return token!;

            // Parallel requests wait for the same new token instead of requesting one each.
            await _gate.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                if (TryGetValid(out token))
                    return token!;

                AccessToken requested = await RequestTokenAsync(ct).ConfigureAwait(false);
                _current = requested;
                return requested.Value;
            }
            finally
            {
                _gate.Release();
            }
        }

        public void Invalidate(string token)
        {
            // Keep a newer token that another request has already received.
            AccessToken? current = _current;
            if (current?.Value == token)
                Interlocked.CompareExchange(ref _current, null, current);
        }

        private bool TryGetValid(out string? token)
        {
            AccessToken? current = _current;
            token = current != null && _time.GetUtcNow() < current.ValidUntil ? current.Value : null;
            return token != null;
        }

        private async Task<AccessToken> RequestTokenAsync(CancellationToken ct)
        {
            string path = $"WebUntis/api/sso/v3/{ApiRequest.Segment(_credentials.TenantId)}/token";
            var request = new HttpRequestMessage(HttpMethod.Post, new Uri(_environment.BaseUrl, path))
            {
                Content = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("grant_type", "client_credentials") })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_credentials.ClientId}:{_credentials.Password}")));
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            DateTimeOffset requestedAt = _time.GetUtcNow();
            HttpReply reply = await _gateway.SendAsync(request, Name, ct).ConfigureAwait(false);

            if (!reply.IsSuccess)
                throw new WebUntisAuthenticationException(Name, reply.Status, reply.Reason, reply.Body);

            TokenDto? dto;
            try
            {
                dto = JsonSerializer.Deserialize<TokenDto>(reply.Body, RestJson.Options);
            }
            catch (JsonException ex)
            {
                throw new WebUntisSerializationException(Name, ex);
            }

            if (string.IsNullOrEmpty(dto?.AccessToken))
                throw new WebUntisSerializationException(Name, new InvalidOperationException("Response contains no access token."));

            TimeSpan lifetime = TimeSpan.FromSeconds(dto.ExpiresIn is > 0 ? dto.ExpiresIn.Value : FallbackLifetimeSeconds);
            TimeSpan margin = lifetime / 2 < MaximumSafetyMargin ? lifetime / 2 : MaximumSafetyMargin;
            return new AccessToken(dto.AccessToken, requestedAt + lifetime - margin);
        }

        public void Dispose() => _gate.Dispose();

        private sealed record AccessToken(string Value, DateTimeOffset ValidUntil);

        private sealed class TokenDto
        {
            [JsonPropertyName("access_token")]
            public string? AccessToken { get; init; }

            [JsonPropertyName("expires_in")]
            public int? ExpiresIn { get; init; }
        }
    }
}
