using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class SubstitutionDto
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("lsid")]
        public int LessonId { get; set; }

        [JsonProperty("date")]
        public int Date { get; set; }

        [JsonProperty("startTime")]
        public int StartTime { get; set; }

        [JsonProperty("endTime")]
        public int EndTime { get; set; }

        [JsonProperty("kl")]
        public List<ElementRefDto> Klassen { get; set; }

        [JsonProperty("te")]
        public List<ElementRefDto> Teachers { get; set; }

        [JsonProperty("su")]
        public List<ElementRefDto> Subjects { get; set; }

        [JsonProperty("ro")]
        public List<ElementRefDto> Rooms { get; set; }

        [JsonProperty("txt")]
        public string Text { get; set; }

        [JsonProperty("reschedule")]
        public RescheduleDto Reschedule { get; set; }
    }

    internal sealed class RescheduleDto
    {
        [JsonProperty("date")]
        public int Date { get; set; }

        [JsonProperty("startTime")]
        public int StartTime { get; set; }

        [JsonProperty("endTime")]
        public int EndTime { get; set; }
    }
}
