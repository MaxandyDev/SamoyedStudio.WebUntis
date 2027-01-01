using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Connection;
using WebUntis.Platform;
using WebUntis.Tests.Common;
using WebUntis.Tests.Common.Support;

namespace WebUntis.Tests.Platform.Support
{
    /// <summary>Platform client with simulated server.</summary>
    public sealed class PlatformFixture : IDisposable
    {
        public const string BaseUrl = "https://api.integration.webuntis.dev/WebUntis/api/rest/extern/";

        public FakeApiServer Server { get; } = new();
        public RecordingLogger Logger { get; } = new();
        public PlatformClient Client { get; }

        public PlatformFixture(string response = null)
        {
            Client = new PlatformClient(WebUntisEnvironment.Integration, new ApiCredentials("tenant", "client", "password"),
                new ApiClientOptions { MessageHandler = Server, MaxRequestsPerSecond = 1000 }, Logger);
            if (response != null) Server.Respond(response);
        }

        public void Dispose()
        {
            Client.Dispose();
            Server.Dispose();
        }
    }
}
