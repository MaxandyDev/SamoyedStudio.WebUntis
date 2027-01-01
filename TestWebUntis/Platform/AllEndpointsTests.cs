using System.Net;
using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    /// <summary>Behavior that all Platform endpoints have in common.</summary>
    public class AllEndpointsTests
    {
        public static IEnumerable<object[]> AllCalls => PlatformCalls.All;
        public static IEnumerable<object[]> ReadingCalls => PlatformCalls.Reading;
        public static IEnumerable<object[]> WritingCalls => PlatformCalls.Writing;
        public static IEnumerable<object[]> JsonCalls => PlatformCalls.WithJsonBody;

        [Fact]
        public void AllDocumentedEndpoints_AreCovered() => Assert.Equal(47, AllCalls.Count());

        private static Task<object> Invoke(PlatformFixture api, string name, CancellationToken ct = default)
            => PlatformCalls.Find(name).Invoke(api.Client, ct);

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task Address_And_AllFields(string name)
        {
            PlatformCall call = PlatformCalls.Find(name);
            using var api = new PlatformFixture(call.Response);

            object result = await Invoke(api, name);

            Assert.Equal(PlatformFixture.BaseUrl + call.Url, Assert.Single(api.Server.Calls).Url);
            if (call.IsWriting) Assert.Equal(call.Method, api.Server.LastCall.Method.Method);

            // Every value of the response has to arrive in the result.
            HashSet<string> actual = JsonLeaves.OfObject(result);
            HashSet<string> expected = JsonLeaves.Of(call.Response);
            bool isWrapped = result is System.Collections.ICollection && !call.Response.StartsWith('[');
            Assert.Empty(expected.Select(l => isWrapped ? l[l.IndexOf('[')..] : l).Where(l => !actual.Contains(l)));
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task ServerError_Throws(string name)
        {
            using var api = new PlatformFixture();
            api.Server.Respond("""{"errorCode":"FORBIDDEN","errorMessage":"Access denied.","requestId":"r1","traceId":"t1"}""", HttpStatusCode.Forbidden);

            var ex = await Assert.ThrowsAsync<WebUntisApiException>(() => Invoke(api, name));

            Assert.Equal("FORBIDDEN", ex.ErrorCode);
            Assert.Equal("r1", ex.RequestId);
            Assert.DoesNotContain("?", ex.Method);
        }

        [Theory]
        [MemberData(nameof(JsonCalls))]
        public async Task Writing_SendsExactBody(string name)
        {
            PlatformCall call = PlatformCalls.Find(name);
            using var api = new PlatformFixture(call.Response);

            await Invoke(api, name);

            Assert.Equal(call.Method, api.Server.LastCall.Method.Method);
            Assert.Equal(call.Body, api.Server.LastCall.Body);
            Assert.Equal("application/json", api.Server.LastCall.ContentType);
        }

        [Theory]
        [MemberData(nameof(WritingCalls))]
        public async Task Writing_IsNeverRepeated(string name)
        {
            foreach (HttpStatusCode status in new[] { HttpStatusCode.TooManyRequests, HttpStatusCode.ServiceUnavailable, HttpStatusCode.Unauthorized })
            {
                using var api = new PlatformFixture();
                api.Server.Respond("", status, retryAfter: "0");

                await Assert.ThrowsAsync<WebUntisHttpException>(() => Invoke(api, name));
                Assert.Single(api.Server.Calls);
            }
        }

        [Theory]
        [MemberData(nameof(ReadingCalls))]
        public async Task OverloadedServer_IsAskedAgain(string name)
        {
            using var api = new PlatformFixture();
            api.Server.Respond("", HttpStatusCode.TooManyRequests, retryAfter: "0").Respond(PlatformCalls.Find(name).Response);

            Assert.NotNull(await Invoke(api, name));
            Assert.Equal(2, api.Server.Calls.Count);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task LoggingEnabled_ErrorIsLoggedAndReturnsNull(string name)
        {
            using var api = new PlatformFixture();
            api.Server.Respond("<html>", HttpStatusCode.BadGateway);
            api.Client.EnableLogging = true;

            Assert.True(await Invoke(api, name) is null or false);

            Assert.IsType<WebUntisHttpException>(Assert.Single(api.Logger.Entries, e => e.Level == ELogLevel.Error).Exception);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task Cancellation_ThrowsEvenWithLogging(string name)
        {
            using var api = new PlatformFixture();
            api.Client.EnableLogging = true;
            api.Server.NeverAnswer = true;
            using var cts = new CancellationTokenSource(20);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Invoke(api, name, cts.Token));
        }
    }
}
