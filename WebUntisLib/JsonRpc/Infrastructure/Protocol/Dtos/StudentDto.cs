using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class StudentDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("foreName")]
        public string ForeName { get; set; }

        [JsonProperty("longName")]
        public string LongName { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }
    }
}
