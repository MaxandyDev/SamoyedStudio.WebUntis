using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Application.Interfaces;
using WebUntis.Common.Domain.Connection;
using WebUntis.Common.Infrastructure.Rest;

namespace WebUntis.Tests.Common.Support
{
    /// <summary>Connection with simulated server and clock.</summary>
    internal sealed class ApiFixture : IDisposable
    {
        private readonly ApiConnection _connection;

        public FakeApiServer Server { get; } = new();
        public ManualTimeProvider Time { get; } = new();
        public IRestClient Rest => _connection.Rest;

        public ApiFixture(int maxRequestsPerSecond = 40, TimeSpan? timeout = null)
        {
            _connection = new ApiConnection(WebUntisEnvironment.Integration, new ApiCredentials("tenant 1", "client", "päss:wort"),
                new ApiClientOptions
                {
                    MessageHandler = Server,
                    MaxRequestsPerSecond = maxRequestsPerSecond,
                    Timeout = timeout ?? TimeSpan.FromSeconds(30)
                }, Time);
        }

        public void Dispose()
        {
            _connection.Dispose();
            Server.Dispose();
        }
    }
}
