using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    internal sealed class TimegridDayDto
    {
        [JsonProperty("day")]
        public int Day { get; set; }

        [JsonProperty("timeUnits")]
        public List<TimeUnitDto> TimeUnits { get; set; }
    }

    internal sealed class TimeUnitDto
    {
        [JsonProperty("startTime")]
        public int StartTime { get; set; }

        [JsonProperty("endTime")]
        public int EndTime { get; set; }
    }
}
