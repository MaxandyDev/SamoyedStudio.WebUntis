using Newtonsoft.Json.Linq;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public abstract class EndpointTestBase
    {
        /// <summary>Checks method, parameters, URL and session cookie of the last request.</summary>
        protected static void AssertRequest(TestApi api, string method, string expectedParams)
        {
            RecordedRequest request = api.Server.LastRequest;

            Assert.Equal(HttpMethod.Post, request.HttpMethod);
            Assert.Equal("https://test.webuntis.com/WebUntis/jsonrpc.do?school=meine%20schule", request.Url);
            Assert.Equal("application/json", request.ContentType);
            Assert.Equal("JSESSIONID=" + FakeHttpHandler.DefaultSessionId, request.Cookie);
            Assert.Equal("2.0", (string)request.Body["jsonrpc"]);
            Assert.Equal(method, request.Method);
            Assert.True(JToken.DeepEquals(JToken.Parse(expectedParams), request.Params),
                $"Expected: {expectedParams}, sent: {request.Params}");
        }

        protected static TimeSpan Time(int hours, int minutes) => new(hours, minutes, 0);
    }
}
