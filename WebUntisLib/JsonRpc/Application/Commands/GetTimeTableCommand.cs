using Newtonsoft.Json;
using WebUntis.JsonRpc.Domain.Enums;

namespace WebUntis.JsonRpc.Application.Commands
{
    internal sealed class GetTimetableCommand
    {
        [JsonProperty("id")]
        public int Id { get; }

        [JsonProperty("type")]
        public int Type { get; }

        [JsonProperty("startDate", NullValueHandling = NullValueHandling.Ignore)]
        public int? StartDate { get; }

        [JsonProperty("endDate", NullValueHandling = NullValueHandling.Ignore)]
        public int? EndDate { get; }

        public GetTimetableCommand(int id, EElementType type, int? startDate = null, int? endDate = null)
        {
            Id = id;
            Type = (int)type;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}