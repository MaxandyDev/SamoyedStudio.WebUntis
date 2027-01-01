using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Application.Session;
using WebUntis.JsonRpc.Domain.Entities;
using WebUntis.JsonRpc.Domain.Exceptions;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Client
{
    public class SessionStateTests
    {
        [Fact]
        public async Task Login_StoresSession()
        {
            using var api = await TestApi.LoggedInAsync();

            Assert.True(api.Session.IsAuthenticated);
            Assert.Equal(FakeHttpHandler.DefaultSessionId, api.Session.SessionId);
            Assert.Equal(17, api.Session.PersonId);
            Assert.Equal(2, api.Session.PersonType);
        }

        [Fact]
        public async Task Login_BadCredentials_ThrowsAndStoresNothing()
        {
            using var api = new TestApi();
            api.Server.AuthenticateBody = """{"jsonrpc":"2.0","id":"$ID","error":{"message":"bad credentials","code":-8504}}""";

            var ex = await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.StartSessionAsync("u", "p", "c"));

            Assert.Equal(-8504, ex.ErrorCode);
            Assert.False(api.Session.IsAuthenticated);
        }

        [Fact]
        public async Task Login_BadCredentials_LoggingEnabled_ReturnsNull()
        {
            using var api = new TestApi();
            api.Client.EnableLogging = true;
            api.Server.AuthenticateBody = """{"jsonrpc":"2.0","id":"$ID","error":{"message":"bad credentials","code":-8504}}""";

            Assert.Null(await api.Client.StartSessionAsync("u", "p", "c"));
            Assert.False(api.Session.IsAuthenticated);
        }

        [Theory]
        [InlineData("null")]
        [InlineData("{}")]
        [InlineData("""{"sessionId":"","personType":2,"personId":17}""")]
        public async Task Login_WithoutSessionId_Throws(string result)
        {
            using var api = new TestApi();
            api.Server.AuthenticateBody = "{\"id\":\"$ID\",\"result\":" + result + "}";

            await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.StartSessionAsync("u", "p", "c"));

            Assert.False(api.Session.IsAuthenticated);
        }

        [Fact]
        public async Task Logout_ClearsSession()
        {
            using var api = await TestApi.WithResultAsync("null");

            await api.Client.LogoutSessionAsync();

            AssertCleared(api);
            await Assert.ThrowsAsync<WebUntisNotAuthenticatedException>(() => api.Client.GetTeachersAsync());
        }

        [Fact]
        public async Task Logout_Failed_ClearsSessionAnyway()
        {
            using var api = await TestApi.LoggedInAsync();
            api.Server.Exception = new HttpRequestException("offline");

            await Assert.ThrowsAsync<WebUntisConnectionException>(() => api.Client.LogoutSessionAsync());

            AssertCleared(api);
        }

        [Fact]
        public async Task ExpiredSession_IsClearedLocally_AndLoginWorksAgain()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondError(-8520, "not authenticated");

            await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());
            AssertCleared(api);

            await api.Client.StartSessionAsync("u", "p", "c");
            Assert.Null(api.Server.LastRequest.Cookie);
            api.RespondResult("[]");
            Assert.Empty(await api.Client.GetTeachersAsync());
        }

        [Fact]
        public async Task OtherServerErrors_KeepSession()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondError(-8509, "no right");

            await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());

            Assert.True(api.Session.IsAuthenticated);
        }

        [Fact]
        public async Task RequestIds_AreUnique()
        {
            using var api = await TestApi.WithResultAsync("[]");

            await Task.WhenAll(api.Client.GetTeachersAsync(), api.Client.GetRoomsAsync(), api.Client.GetSubjectsAsync());

            Assert.Equal(4, api.Server.Requests.Select(r => (long)r.Body["id"]).Distinct().Count());
        }

        [Fact]
        public void InMemorySession_RejectsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new InMemorySession().SetSession(null));
        }

        [Fact]
        public void InMemorySession_SetAndClear()
        {
            var session = new InMemorySession();
            Assert.False(session.IsAuthenticated);

            session.SetSession(new SessionInfo("abc", 1, 5));
            Assert.True(session.IsAuthenticated);

            session.Clear();
            Assert.False(session.IsAuthenticated);
            Assert.Null(session.SessionId);
        }

        private static void AssertCleared(TestApi api)
        {
            Assert.False(api.Session.IsAuthenticated);
            Assert.Null(api.Session.SessionId);
            Assert.Equal(0, api.Session.PersonId);
            Assert.Equal(0, api.Session.PersonType);
        }
    }
}
