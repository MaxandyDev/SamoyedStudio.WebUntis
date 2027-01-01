using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Application.Commands
{
    internal sealed class GetSubstitutionsCommand
    {
        [JsonProperty("startDate")]
        public int StartDate { get; }

        [JsonProperty("endDate")]
        public int EndDate { get; }

        [JsonProperty("departmentId")]
        public int DepartmentId { get; }

        public GetSubstitutionsCommand(int startDate, int endDate, int departmentId = 0)
        {
            StartDate = startDate;
            EndDate = endDate;
            DepartmentId = departmentId;
        }
    }
}
