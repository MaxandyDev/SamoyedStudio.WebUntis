using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Application.Commands
{
    /// <summary>Command for the simple getClassregEvents endpoint (all students in a date range).</summary>
    internal sealed class GetClassregEventsCommand
    {
        [JsonProperty("startDate")]
        public int StartDate { get; }

        [JsonProperty("endDate")]
        public int EndDate { get; }

        public GetClassregEventsCommand(int startDate, int endDate)
        {
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
