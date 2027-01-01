using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Application.Commands
{
    internal sealed class AuthenticateCommand
    {
        [JsonProperty("user")]
        public string User { get; }

        [JsonProperty("password")]
        public string Password { get; }

        [JsonProperty("client")]
        public string Client { get; }

        public AuthenticateCommand(string user, string password, string client)
        {
            User = user;
            Password = password;
            Client = client;
        }
    }
}
