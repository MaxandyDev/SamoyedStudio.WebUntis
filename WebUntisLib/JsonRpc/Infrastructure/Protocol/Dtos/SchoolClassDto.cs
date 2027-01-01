using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal class SchoolClassDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("longName")]
        public string LongName { get; set; }

        [JsonProperty("foreColor")]
        public string ForeColor { get; set; }

        [JsonProperty("backColor")]
        public string BackColor { get; set; }

        [JsonProperty("did")]
        public int? Did { get; set; }

        [JsonProperty("teacher1")]
        public int? TeacherOneId { get; set; }

        [JsonProperty("teacher2")]
        public int? TeacherTwoId { get; set; }
    }
}
