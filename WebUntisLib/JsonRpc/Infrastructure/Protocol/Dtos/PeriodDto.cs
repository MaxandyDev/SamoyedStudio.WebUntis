using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    /// <summary>Item of the getTimetable result.</summary>
    internal sealed class PeriodDto
    {
        [JsonProperty("id")]
        public long Id { get; set; }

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

        // The server omits the following five fields if they are empty.
        [JsonProperty("lstype")]
        public string LessonType { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("lstext")]
        public string LessonText { get; set; }

        [JsonProperty("statflags")]
        public string StatFlags { get; set; }

        [JsonProperty("activityType")]
        public string ActivityType { get; set; }

        // Only in the customizable variant with the matching show* option.
        [JsonProperty("info")]
        public string Info { get; set; }

        [JsonProperty("substText")]
        public string SubstitutionText { get; set; }

        [JsonProperty("lsnumber")]
        public int? LessonNumber { get; set; }

        [JsonProperty("sg")]
        public string StudentGroup { get; set; }

        [JsonProperty("bkRemark")]
        public string BookingRemark { get; set; }

        [JsonProperty("bkText")]
        public string BookingText { get; set; }
    }
}