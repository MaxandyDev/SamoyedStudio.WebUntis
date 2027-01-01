using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class ClassregCategoryGroupDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
