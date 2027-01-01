using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class SchoolyearDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("startDate")]
        public int StartDate { get; set; }

        [JsonProperty("endDate")]
        public int EndDate { get; set; }
    }
}
