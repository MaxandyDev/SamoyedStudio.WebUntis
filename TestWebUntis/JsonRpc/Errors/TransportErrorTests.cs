using System.Net;
using WebUntis.Common.Domain.Exceptions;
using WebUntis.JsonRpc.Domain.Exceptions;
using WebUntis.JsonRpc.Infrastructure.Protocol;
using WebUntis.JsonRpc.Infrastructure.Transport;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Errors
{
    public class TransportErrorTests
    {
        [Fact]
        public async Task Timeout_ThrowsTimeoutException()
        {
            var timeout = TimeSpan.FromMilliseconds(100);
            using var api = await TestApi.LoggedInAsync(timeout);
            api.Server.NeverAnswer = true;

            var ex = await Assert.ThrowsAsync<WebUntisTimeoutException>(() => api.Client.GetTeachersAsync());

            Assert.Equal(timeout, ex.Timeout);
            Assert.Equal("getTeachers", ex.Method);
        }

        [Fact]
        public async Task ConnectionFailure_ThrowsConnectionException()
        {
            using var api = await TestApi.LoggedInAsync();
            var cause = new HttpRequestException("Host nicht erreichbar");
            api.Server.Exception = cause;

            var ex = await Assert.ThrowsAsync<WebUntisConnectionException>(() => api.Client.GetTeachersAsync());

            Assert.Same(cause, ex.InnerException);
            Assert.Equal(api.Client.Server, ex.Server);
            Assert.Equal("getTeachers", ex.Method);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, "")]
        [InlineData(HttpStatusCode.Forbidden, "<html>")]
        [InlineData(HttpStatusCode.InternalServerError, "<html>")]
        [InlineData(HttpStatusCode.ServiceUnavailable, "{}")]
        public async Task HttpErrorStatus_ThrowsHttpException(HttpStatusCode status, string body)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw(body, status);

            var ex = await Assert.ThrowsAsync<WebUntisHttpException>(() => api.Client.GetTeachersAsync());

            Assert.Equal(status, ex.StatusCode);
            Assert.Equal(body, ex.ResponseBody);
            Assert.False(string.IsNullOrEmpty(ex.ReasonPhrase));
        }

        [Fact]
        public async Task HttpErrorStatus_WithJsonRpcError_ThrowsServerException()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondError(-32601, "method not found");
            api.Server.Status = HttpStatusCode.InternalServerError;

            var ex = await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());

            Assert.Equal(-32601, ex.ErrorCode);
        }

        [Theory]
        [InlineData("null")]
        [InlineData("\"error\"")]
        [InlineData("99999")]
        public async Task ServerError_IsReported_ForAnyResponseId(string id)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondError(-32700, "parse error", id);

            var ex = await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());

            Assert.Equal(-32700, ex.ErrorCode);
        }

        [Fact]
        public async Task ServerError_KeepsErrorData()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw("""{"id":"$ID","error":{"code":-1,"message":"m","data":"Details"}}""");

            var ex = await Assert.ThrowsAsync<WebUntisServerException>(() => api.Client.GetTeachersAsync());

            Assert.Equal("Details", ex.ErrorData);
        }

        [Theory]
        [InlineData("")]
        [InlineData("<html>Login</html>")]
        [InlineData("{\"result\":[")]
        [InlineData("[]")]
        [InlineData("null")]
        public async Task UnreadableBody_ThrowsSerializationException(string body)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw(body);

            var ex = await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.GetTeachersAsync());

            Assert.NotNull(ex.InnerException);
        }

        [Fact]
        public async Task ForeignResponseId_ThrowsSerializationException()
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw("""{"jsonrpc":"2.0","id":"999","result":[]}""");

            var ex = await Assert.ThrowsAsync<WebUntisSerializationException>(() => api.Client.GetTeachersAsync());

            Assert.Contains("999", ex.Message);
        }

        [Theory]
        [InlineData("""{"id":$ID,"result":[]}""")]
        [InlineData("""{"id":"$ID","result":[]}""")]
        [InlineData("""{"result":[]}""")]
        public async Task ResponseId_CanBeNumberTextOrMissing(string body)
        {
            using var api = await TestApi.LoggedInAsync();
            api.RespondRaw(body);

            Assert.Empty(await api.Client.GetTeachersAsync());
        }

        [Fact]
        public async Task DateLikeText_IsNotChanged()
        {
            using var api = await TestApi.WithResultAsync("""[{"id":1,"name":"2020-01-01T00:00:00Z"}]""");

            Assert.Equal("2020-01-01T00:00:00Z", Assert.Single(await api.Client.GetRoomsAsync()).Name);
        }

        [Fact]
        public void NullHandler_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new HttpJsonRpcTransport((HttpMessageHandler)null));
        }

        [Fact]
        public async Task EmptyServer_Throws()
        {
            using var transport = new HttpJsonRpcTransport();
            var request = new JsonRpcRequest<object> { Id = 1, Method = "x" };

            await Assert.ThrowsAsync<ArgumentException>(
                () => transport.SendAsync<object, object>(" ", request, null, CancellationToken.None));
        }

        [Fact]
        public async Task CustomCookieName_IsUsed()
        {
            using var server = new FakeHttpHandler { Body = """{"id":1,"result":1}""" };
            using var transport = new HttpJsonRpcTransport(server, "SESSION");
            var request = new JsonRpcRequest<object> { Id = 1, Method = "x", Params = new object() };

            await transport.SendAsync<object, int>("https://test/", request, "abc", CancellationToken.None);

            Assert.Equal("SESSION=abc", server.LastRequest.Cookie);
        }
    }
}
