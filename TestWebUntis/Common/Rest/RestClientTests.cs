using System.Net;
using WebUntis.Common.Application.Requests;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Tests.Common.Support;

namespace WebUntis.Tests.Common.Rest
{
    public class RestClientTests
    {
        private sealed record Item(string Name, int? Number, string Missing);

        private static readonly ApiRequest Request = ApiRequest.Get("WebUntis/api/rooms");

        [Fact]
        public async Task Get_BuildsUrlAndReadsResult()
        {
            using var api = new ApiFixture();
            api.Server.Respond("""{"name":"Müller","number":5,"unknown":{}}""");

            Item item = await api.Rest.SendAsync<Item>(
                ApiRequest.Get("a/" + ApiRequest.Segment("x/ä?")).With("filter", "role='student' AND a~'ö'").With("none", null), default);

            Assert.Equal(new Item("Müller", 5, null), item);
            Assert.Equal(HttpMethod.Get, api.Server.LastCall.Method);
            Assert.Equal("https://api.integration.webuntis.dev/a/x%2F%C3%A4%3F?filter=role%3D%27student%27%20AND%20a~%27%C3%B6%27", api.Server.LastCall.Url);
            Assert.Null(api.Server.LastCall.Body);
        }

        [Fact]
        public async Task Write_SendsJsonWithoutNullValues()
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.NoContent);

            await api.Rest.SendAsync(ApiRequest.Patch("a", new Item("x", null, "")), default);

            Assert.Equal(HttpMethod.Patch, api.Server.LastCall.Method);
            Assert.Equal("application/json", api.Server.LastCall.ContentType);
            Assert.Equal("""{"name":"x","missing":""}""", api.Server.LastCall.Body);
        }

        [Theory]
        [InlineData("")]
        [InlineData("null")]
        [InlineData("<html>")]
        [InlineData("[]")]
        public async Task UnreadableResult_ThrowsSerializationException(string body)
        {
            using var api = new ApiFixture();
            api.Server.Respond(body);

            var ex = await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Rest.SendAsync<Item>(Request, default));

            Assert.Equal("GET WebUntis/api/rooms", ex.Method);
        }

        [Fact]
        public async Task ConnectionFailure_ThrowsWithoutParameters()
        {
            using var api = new ApiFixture();
            api.Server.Exception = new HttpRequestException("offline");

            var ex = await Assert.ThrowsAsync<WebUntisConnectionException>(
                () => api.Rest.SendAsync(ApiRequest.Get("students").With("name", "Secret"), default));

            Assert.Equal("https://api.integration.webuntis.dev/students", ex.Server);
            Assert.DoesNotContain("Secret", ex.ToString());
        }

        [Fact]
        public async Task Timeout_And_Cancellation_AreDistinguished()
        {
            using var api = new ApiFixture(timeout: TimeSpan.FromMilliseconds(100));
            api.Server.NeverAnswer = true;
            await Assert.ThrowsAsync<WebUntisTimeoutException>(() => api.Rest.SendAsync(Request, default));

            using var cts = new CancellationTokenSource(20);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => api.Rest.SendAsync(Request, cts.Token));
        }

        [Fact]
        public async Task RejectedToken_IsRenewedOnce()
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.Unauthorized).Respond("{}");

            await api.Rest.SendAsync(Request, default);

            Assert.Equal(new[] { "Bearer token-1", "Bearer token-2" }, api.Server.Calls.Select(c => c.Authorization));
        }

        [Fact]
        public async Task PermanentlyRejectedToken_Throws()
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.Unauthorized);

            var ex = await Assert.ThrowsAsync<WebUntisHttpException>(() => api.Rest.SendAsync(Request, default));

            Assert.Equal(HttpStatusCode.Unauthorized, ex.StatusCode);
            Assert.Equal(2, api.Server.Calls.Count);
        }

        [Theory]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.ServiceUnavailable)]
        public async Task OverloadedServer_IsAskedAgain(HttpStatusCode status)
        {
            using var api = new ApiFixture();
            api.Server.Respond("", status).Respond("", status, retryAfter: "7").Respond("{}");

            await api.Rest.SendAsync(Request, default);

            Assert.Equal(3, api.Server.Calls.Count);
            Assert.Equal(new[] { TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(7) }, api.Time.Delays);
        }

        [Fact]
        public async Task OverloadedServer_RetryAfterDate_IsRespected()
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.TooManyRequests, retryAfter: "Thu, 01 Jan 2026 00:00:05 GMT").Respond("{}");

            await api.Rest.SendAsync(Request, default);

            Assert.Equal(new[] { TimeSpan.FromSeconds(5) }, api.Time.Delays);
        }

        [Theory]
        [InlineData(null, 3)]
        [InlineData("3600", 1)]
        public async Task OverloadedServer_GivesUp(string retryAfter, int calls)
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.TooManyRequests, retryAfter);

            var ex = await Assert.ThrowsAsync<WebUntisHttpException>(() => api.Rest.SendAsync(Request, default));

            Assert.Equal(HttpStatusCode.TooManyRequests, ex.StatusCode);
            Assert.Equal(calls, api.Server.Calls.Count);
        }

        [Theory]
        [InlineData("POST", HttpStatusCode.TooManyRequests)]
        [InlineData("POST", HttpStatusCode.ServiceUnavailable)]
        [InlineData("POST", HttpStatusCode.Unauthorized)]
        [InlineData("PUT", HttpStatusCode.ServiceUnavailable)]
        [InlineData("PATCH", HttpStatusCode.ServiceUnavailable)]
        [InlineData("DELETE", HttpStatusCode.ServiceUnavailable)]
        public async Task WritingRequests_AreNeverRepeated(string method, HttpStatusCode status)
        {
            using var api = new ApiFixture();
            api.Server.Respond("", status);
            ApiRequest request = method switch
            {
                "POST" => ApiRequest.Post("a", new { }),
                "PUT" => ApiRequest.Put("a", new { }),
                "PATCH" => ApiRequest.Patch("a", new { }),
                _ => ApiRequest.Delete("a")
            };

            await Assert.ThrowsAsync<WebUntisHttpException>(() => api.Rest.SendAsync(request, default));

            Assert.Equal(method, Assert.Single(api.Server.Calls).Method.Method);
        }

        [Fact]
        public async Task PostThatOnlyReads_IsRepeated()
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.ServiceUnavailable).Respond("""{"b":[1]}""");

            var result = await api.Rest.SendAsync<List<int>>(ApiRequest.Post("a", new { x = 1 }).AsQuery().Unwrap("a", "b"), default);

            Assert.Equal(new[] { 1 }, result);
            Assert.Equal(new[] { """{"x":1}""", """{"x":1}""" }, api.Server.Calls.Select(c => c.Body));
        }

        [Fact]
        public async Task ServerError_IsNotRepeated()
        {
            using var api = new ApiFixture();
            api.Server.Respond("", HttpStatusCode.InternalServerError);

            await Assert.ThrowsAsync<WebUntisHttpException>(() => api.Rest.SendAsync(Request, default));

            Assert.Single(api.Server.Calls);
        }

        [Fact]
        public async Task RequestLimit_DelaysFurtherRequests()
        {
            using var api = new ApiFixture(maxRequestsPerSecond: 3);

            // The token request counts as well.
            await api.Rest.SendAsync(Request, default);
            await api.Rest.SendAsync(Request, default);
            Assert.Empty(api.Time.Delays);

            await api.Rest.SendAsync(Request, default);
            Assert.Equal(new[] { TimeSpan.FromSeconds(1) }, api.Time.Delays);
        }

        [Theory]
        [InlineData(".")]
        [InlineData("..")]
        [InlineData(" ")]
        public void DangerousPathSegment_Throws(string value)
        {
            Assert.Throws<ArgumentException>(() => ApiRequest.Segment(value));
        }
    }
}
