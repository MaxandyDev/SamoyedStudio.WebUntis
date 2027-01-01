using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Application.Commands
{
    internal sealed class GetExamsCommand
    {
        [JsonProperty("examTypeId")]
        public string ExamTypeId { get; }

        [JsonProperty("startDate")]
        public string StartDate { get; }

        [JsonProperty("endDate")]
        public string EndDate { get; }

        public GetExamsCommand(int examTypeId, int startDate, int endDate)
        {
            ExamTypeId = examTypeId.ToString();
            StartDate = startDate.ToString();
            EndDate = endDate.ToString();
        }
    }
}
