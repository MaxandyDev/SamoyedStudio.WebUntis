using WebUntis.Common.Domain.Enums;
using WebUntis.JsonRpc.Application.Interfaces;
using WebUntis.JsonRpc.Application.Session;
using WebUntis.JsonRpc.Infrastructure.Protocol;
using WebUntis.JsonRpc;
using WebUntis.Tests.Common;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Client
{
    public class ClientConfigurationTests
    {
        [Theory]
        [InlineData("school.webuntis.com", "https://school.webuntis.com/WebUntis/jsonrpc.do")]
        [InlineData(" school.webuntis.com/ ", "https://school.webuntis.com/WebUntis/jsonrpc.do")]
        [InlineData("http://localhost:8080", "http://localhost:8080/WebUntis/jsonrpc.do")]
        [InlineData("https://school.webuntis.com/WebUntis", "https://school.webuntis.com/WebUntis/jsonrpc.do")]
        [InlineData("https://school.webuntis.com/WebUntis/?school=andere#/login", "https://school.webuntis.com/WebUntis/jsonrpc.do")]
        [InlineData("https://school.webuntis.com/WebUntis/jsonrpc.do", "https://school.webuntis.com/WebUntis/jsonrpc.do")]
        [InlineData("https://proxy/untis", "https://proxy/untis")]
        public void Server_IsCompleted(string input, string expected)
        {
            using var client = new JsonRpcClient(input, "Schule & Söhne");

            Assert.Equal(expected + "?school=Schule%20%26%20S%C3%B6hne", client.Server);
        }

        [Fact]
        public void ChangingSchoolAndServer_UpdatesUrl()
        {
            using var client = new JsonRpcClient("a.de", "s1");

            client.School = "s2";
            Assert.Equal("https://a.de/WebUntis/jsonrpc.do?school=s2", client.Server);

            client.Server = "b.de";
            Assert.Equal("https://b.de/WebUntis/jsonrpc.do?school=s2", client.Server);
            Assert.Equal("s2", client.School);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("http://")]
        public void InvalidServer_Throws(string server)
        {
            Assert.ThrowsAny<ArgumentException>(() => new JsonRpcClient(server, "schule"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        public void InvalidSchool_Throws(string school)
        {
            Assert.Throws<ArgumentException>(() => new JsonRpcClient("a.de", school));

            using var client = new JsonRpcClient("a.de", "schule");
            Assert.Throws<ArgumentException>(() => client.School = school);
            Assert.Equal("schule", client.School);
        }

        [Fact]
        public void InvalidServerSetter_ThrowsAndKeepsValue()
        {
            using var client = new JsonRpcClient("a.de", "schule");
            string before = client.Server;

            Assert.Throws<ArgumentException>(() => client.Server = " ");

            Assert.Equal(before, client.Server);
        }

        [Fact]
        public void MissingDependencies_Throw()
        {
            var transport = new DisposableTransport();
            var session = new InMemorySession();
            var logger = new RecordingLogger();

            Assert.Throws<ArgumentNullException>(() => new JsonRpcClient("a", "b", null, session, logger));
            Assert.Throws<ArgumentNullException>(() => new JsonRpcClient("a", "b", transport, null, logger));
            Assert.Throws<ArgumentNullException>(() => new JsonRpcClient("a", "b", transport, session, null));
        }

        [Fact]
        public void LoggingSettings_ArePassedToLogger()
        {
            using var api = new TestApi();

            api.Client.SetLogFilePath("x.log");
            api.Client.SetLogLevel(ELogLevel.Debug);
            api.Client.ConfigureLogging(o => o.MaxFileSizeBytes = 5);

            Assert.Equal("x.log", api.Logger.Options.FilePath);
            Assert.Equal(ELogLevel.Debug, api.Logger.Options.MinimumLevel);
            Assert.Equal(5, api.Logger.Options.MaxFileSizeBytes);
            Assert.Throws<ArgumentNullException>(() => api.Client.ConfigureLogging(null));
        }

        [Fact]
        public void Dispose_DisposesTransport()
        {
            var transport = new DisposableTransport();

            new JsonRpcClient("a", "b", transport, new InMemorySession(), new RecordingLogger()).Dispose();

            Assert.Equal("Dispose", transport.Disposed);
        }

        [Fact]
        public async Task DisposeAsync_DisposesTransport()
        {
            var transport = new DisposableTransport();
            await using (new JsonRpcClient("a", "b", transport, new InMemorySession(), new RecordingLogger())) { }
            Assert.Equal("Dispose", transport.Disposed);

            var asyncTransport = new AsyncDisposableTransport();
            await using (new JsonRpcClient("a", "b", asyncTransport, new InMemorySession(), new RecordingLogger())) { }
            Assert.True(asyncTransport.Disposed);
        }

        private sealed class DisposableTransport : IJsonRpcTransport, IDisposable
        {
            public string Disposed { get; private set; }

            public void Dispose() => Disposed = "Dispose";

            public Task<TResult> SendAsync<TParams, TResult>(string server, JsonRpcRequest<TParams> request,
                string sessionId, CancellationToken ct) => Task.FromResult(default(TResult));
        }

        private sealed class AsyncDisposableTransport : IJsonRpcTransport, IAsyncDisposable
        {
            public bool Disposed { get; private set; }

            public ValueTask DisposeAsync()
            {
                Disposed = true;
                return ValueTask.CompletedTask;
            }

            public Task<TResult> SendAsync<TParams, TResult>(string server, JsonRpcRequest<TParams> request,
                string sessionId, CancellationToken ct) => Task.FromResult(default(TResult));
        }
    }
}
