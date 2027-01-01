using System.Net;
using WebUntis.Common.Infrastructure.Logging;
using WebUntis.JsonRpc.Application.Session;
using WebUntis.JsonRpc.Infrastructure.Transport;
using WebUntis.JsonRpc;
using WebUntis.Tests.Common;

namespace WebUntis.Tests.JsonRpc.Support
{
    /// <summary>Client with a simulated server. The real HttpJsonRpcTransport is part of the test.</summary>
    public sealed class TestApi : IDisposable
    {
        public FakeHttpHandler Server { get; } = new();
        public InMemorySession Session { get; } = new();
        public RecordingLogger Logger { get; } = new();
        public JsonRpcClient Client { get; }

        public TestApi(TimeSpan? timeout = null)
        {
            Client = new JsonRpcClient("test.webuntis.com", "meine schule",
                new HttpJsonRpcTransport(Server, timeout: timeout), Session, Logger);
        }

        public static async Task<TestApi> LoggedInAsync(TimeSpan? timeout = null)
        {
            var api = new TestApi(timeout);
            await api.Client.StartSessionAsync("user", "password", "test");
            return api;
        }

        /// <summary>Logged-in client whose next responses contain the given result.</summary>
        public static async Task<TestApi> WithResultAsync(string result)
        {
            var api = await LoggedInAsync();
            api.RespondResult(result);
            return api;
        }

        public void RespondResult(string result)
            => Server.Body = "{\"jsonrpc\":\"2.0\",\"id\":\"$ID\",\"result\":" + result + "}";

        public void RespondError(int code, string message, string id = "\"$ID\"")
            => Server.Body = "{\"jsonrpc\":\"2.0\",\"id\":" + id + ",\"error\":{\"code\":" + code + ",\"message\":\"" + message + "\"}}";

        public void RespondRaw(string body, HttpStatusCode status = HttpStatusCode.OK)
        {
            Server.Body = body;
            Server.Status = status;
        }

        public void Dispose()
        {
            Client.Dispose();
            Server.Dispose();
        }
    }
}
