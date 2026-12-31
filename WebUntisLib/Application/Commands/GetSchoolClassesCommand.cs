using Newtonsoft.Json;

namespace WebUntis.Application.Commands
{
    internal class GetSchoolClassesCommand
    {
        [JsonProperty("schoolyearId", NullValueHandling = NullValueHandling.Ignore)]
        public int? SchoolYearId { get; }

        public GetSchoolClassesCommand(int? schoolYearId)
        {
            SchoolYearId = schoolYearId;
        }
    }
}
