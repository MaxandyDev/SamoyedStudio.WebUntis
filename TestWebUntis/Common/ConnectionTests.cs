using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Diagnostics;
using WebUntis.Common.Domain.Connection;
using WebUntis.Common.Domain.Enums;
using WebUntis.Common.Infrastructure.Rest;

namespace WebUntis.Tests.Common
{
    public class ConnectionTests
    {
        [Fact]
        public void Environments_HaveOfficialAddresses()
        {
            Assert.Equal("https://api.integration.webuntis.dev/", WebUntisEnvironment.Integration.BaseUrl.AbsoluteUri);
            Assert.Equal("https://api.webuntis.com/", WebUntisEnvironment.Production.BaseUrl.AbsoluteUri);
            Assert.Equal("Production", WebUntisEnvironment.Production.ToString());
        }

        [Theory]
        [InlineData("https://example.com", "https://example.com/")]
        [InlineData("https://example.com/api/?x=1", "https://example.com/api/")]
        [InlineData("http://localhost:5000", "http://localhost:5000/")]
        public void CustomEnvironment_IsNormalized(string url, string expected)
        {
            Assert.Equal(expected, WebUntisEnvironment.Custom("Test", new Uri(url)).BaseUrl.AbsoluteUri);
        }

        [Theory]
        [InlineData("http://example.com")]
        [InlineData("ftp://example.com")]
        public void CustomEnvironment_RequiresEncryption(string url)
        {
            Assert.Throws<ArgumentException>(() => WebUntisEnvironment.Custom("Test", new Uri(url)));
        }

        [Theory]
        [InlineData("", "c", "p")]
        [InlineData("t", " ", "p")]
        [InlineData("t", "c", "")]
        [InlineData("t", "c:d", "p")]
        public void InvalidCredentials_Throw(string tenant, string client, string password)
        {
            Assert.Throws<ArgumentException>(() => new ApiCredentials(tenant, client, password));
        }

        [Fact]
        public void Credentials_DoNotRevealPassword()
        {
            Assert.Equal("t/c", new ApiCredentials("t", "c", "secret").ToString());
        }

        [Fact]
        public void InvalidOptions_Throw()
        {
            var credentials = new ApiCredentials("t", "c", "p");

            Assert.Throws<ArgumentNullException>(() => new ApiConnection(null, credentials));
            Assert.Throws<ArgumentNullException>(() => new ApiConnection(WebUntisEnvironment.Integration, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ApiConnection(WebUntisEnvironment.Integration, credentials,
                new ApiClientOptions { MaxRequestsPerSecond = 0 }));
        }

        [Fact]
        public async Task Executor_ThrowsOrLogs()
        {
            var logger = new RecordingLogger();
            var diagnostics = new ClientDiagnostics(logger);
            var executor = new ApiExecutor(null, diagnostics);

            await Assert.ThrowsAsync<InvalidOperationException>(() => executor.ExecuteAsync<string>("call", _ => throw new InvalidOperationException()));
            Assert.Empty(logger.Entries);

            diagnostics.EnableLogging = true;
            Assert.Null(await executor.ExecuteAsync<string>("call", _ => throw new InvalidOperationException()));
            Assert.False(await executor.ExecuteAsync("call", _ => Task.FromException(new InvalidOperationException())));
            Assert.True(await executor.ExecuteAsync("call", _ => Task.CompletedTask));
            Assert.Equal(2, logger.Entries.Count(e => e.Level == ELogLevel.Error));
            await Assert.ThrowsAsync<OperationCanceledException>(
                () => executor.ExecuteAsync("call", _ => Task.FromException(new OperationCanceledException())));
        }
    }
}
