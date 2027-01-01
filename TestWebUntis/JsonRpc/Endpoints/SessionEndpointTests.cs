using Newtonsoft.Json.Linq;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class SessionEndpointTests : EndpointTestBase
    {
        [Fact]
        public async Task StartSession_SendsCredentials_AndReturnsSession()
        {
            using var api = new TestApi();

            var session = await api.Client.StartSessionAsync("ANDROID", "PASSWORD", "CLIENT");

            var request = api.Server.LastRequest;
            Assert.Equal("authenticate", request.Method);
            Assert.True(JToken.DeepEquals(
                JToken.Parse("""{"user":"ANDROID","password":"PASSWORD","client":"CLIENT"}"""), request.Params));
            Assert.Null(request.Cookie);
            Assert.EndsWith("?school=meine%20schule", request.Url);

            Assert.Equal(FakeHttpHandler.DefaultSessionId, session.SessionId);
            Assert.Equal(2, session.PersonType);
            Assert.Equal(17, session.PersonId);
        }

        [Fact]
        public async Task Logout_SendsSession_AndReturnsTrue()
        {
            using var api = await TestApi.WithResultAsync("null");

            Assert.True(await api.Client.LogoutSessionAsync());

            AssertRequest(api, "logout", "{}");
        }

        [Fact]
        public async Task Logout_AcceptsResponseWithoutResult()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw("""{"jsonrpc":"2.0","id":"$ID"}""");

            Assert.True(await api.Client.LogoutSessionAsync());
        }
    }
}
