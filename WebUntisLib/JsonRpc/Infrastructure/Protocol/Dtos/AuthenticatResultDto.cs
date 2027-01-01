using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class AuthenticateResultDto
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("personId")]
        public int PersonId { get; set; }
    }
}
