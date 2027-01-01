using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    /// <summary>Element reference as found in "kl", "te", "su", "ro" arrays. Extended fields are only
    /// present in customizable timetable and substitution responses.</summary>
    internal sealed class ElementRefDto
    {
        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("longName")]
        public string LongName { get; set; }

        [JsonProperty("externalkey")]
        public string ExternalKey { get; set; }

        [JsonProperty("orgid")]
        public int? OrgId { get; set; }

        [JsonProperty("orgname")]
        public string OrgName { get; set; }

        [JsonProperty("orgexternalkey")]
        public string OrgExternalKey { get; set; }
    }
}
