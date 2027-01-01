using System.Net;
using System.Text;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Tests.Common.Support;

namespace WebUntis.Tests.Common.Rest
{
    public class TokenTests
    {
        private static readonly ApiRequest Request = ApiRequest.Get("rooms");

        [Fact]
        public async Task Token_IsRequestedWithClientCredentials()
        {
            using var api = new ApiFixture();

            await api.Rest.SendAsync(Request, default);

            ApiCall call = Assert.Single(api.Server.TokenCalls);
            Assert.Equal(HttpMethod.Post, call.Method);
            Assert.Equal("https://api.integration.webuntis.dev/WebUntis/api/sso/v3/tenant%201/token", call.Url);
            Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("client:päss:wort")), call.Authorization);
            Assert.Equal("application/x-www-form-urlencoded", call.ContentType);
            Assert.Equal("grant_type=client_credentials", call.Body);
            Assert.Equal("Bearer token-1", api.Server.LastCall.Authorization);
        }

        [Fact]
        public async Task Token_IsReusedUntilShortlyBeforeItExpires()
        {
            using var api = new ApiFixture();

            await api.Rest.SendAsync(Request, default);
            api.Time.Advance(TimeSpan.FromSeconds(149));
            await api.Rest.SendAsync(Request, default);
            Assert.Single(api.Server.TokenCalls);

            api.Time.Advance(TimeSpan.FromSeconds(1));
            await api.Rest.SendAsync(Request, default);
            Assert.Equal(2, api.Server.TokenCalls.Count);
            Assert.Equal("Bearer token-2", api.Server.LastCall.Authorization);
        }

        [Theory]
        [InlineData("""{"access_token":"a","expires_in":20}""", 10)]
        [InlineData("""{"access_token":"a"}""", 30)]
        [InlineData("""{"access_token":"a","expires_in":0}""", 30)]
        public async Task ShortOrMissingLifetime_IsHandled(string body, int validSeconds)
        {
            using var api = new ApiFixture();
            api.Server.TokenBody = body;

            await api.Rest.SendAsync(Request, default);
            api.Time.Advance(TimeSpan.FromSeconds(validSeconds - 1));
            await api.Rest.SendAsync(Request, default);
            Assert.Single(api.Server.TokenCalls);

            api.Time.Advance(TimeSpan.FromSeconds(1));
            await api.Rest.SendAsync(Request, default);
            Assert.Equal(2, api.Server.TokenCalls.Count);
        }

        [Fact]
        public async Task ParallelRequests_ShareOneToken()
        {
            using var api = new ApiFixture();
            api.Server.TokenDelay = TimeSpan.FromMilliseconds(50);

            await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => api.Rest.SendAsync(Request, default)));

            Assert.Single(api.Server.TokenCalls);
            Assert.Equal(10, api.Server.Calls.Count);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.BadRequest)]
        public async Task RejectedCredentials_ThrowAuthenticationException(HttpStatusCode status)
        {
            using var api = new ApiFixture();
            api.Server.TokenStatus = status;
            api.Server.TokenBody = "invalid_client";

            var ex = await Assert.ThrowsAsync<WebUntisAuthenticationException>(() => api.Rest.SendAsync(Request, default));

            Assert.Equal(status, ex.StatusCode);
            Assert.Equal("invalid_client", ex.ResponseBody);
            Assert.DoesNotContain("wort", ex.ToString());
            Assert.Empty(api.Server.Calls);
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("null")]
        [InlineData("<html>")]
        public async Task UnreadableToken_ThrowsSerializationException(string body)
        {
            using var api = new ApiFixture();
            api.Server.TokenBody = body;

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Rest.SendAsync(Request, default));
        }
    }
}
