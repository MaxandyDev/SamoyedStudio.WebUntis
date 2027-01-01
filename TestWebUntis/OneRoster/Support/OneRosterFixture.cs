using WebUntis.Common.Application.Configuration;
using WebUntis.Common.Domain.Connection;
using WebUntis.OneRoster;
using WebUntis.Tests.Common;
using WebUntis.Tests.Common.Support;

namespace WebUntis.Tests.OneRoster.Support
{
    /// <summary>OneRoster client with simulated server.</summary>
    public sealed class OneRosterFixture : IDisposable
    {
        public const string BaseUrl = "https://api.integration.webuntis.dev/ims/oneroster/v1p1/";

        public FakeApiServer Server { get; } = new();
        public RecordingLogger Logger { get; } = new();
        public OneRosterClient Client { get; }

        public OneRosterFixture(string response = null)
        {
            Client = new OneRosterClient(WebUntisEnvironment.Integration, new ApiCredentials("tenant", "client", "password"),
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
