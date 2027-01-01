using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class ExamDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("classes")]
        public List<int> Classes { get; set; }

        [JsonProperty("teachers")]
        public List<int> Teachers { get; set; }

        [JsonProperty("students")]
        public List<int> Students { get; set; }

        [JsonProperty("subject")]
        public int Subject { get; set; }

        [JsonProperty("date")]
        public int Date { get; set; }

        [JsonProperty("startTime")]
        public int StartTime { get; set; }

        [JsonProperty("endTime")]
        public int EndTime { get; set; }
    }
}
