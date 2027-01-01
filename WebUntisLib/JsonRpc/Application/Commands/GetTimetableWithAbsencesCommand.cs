using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Application.Commands
{
    internal sealed class GetTimetableWithAbsencesCommand
    {
        [JsonProperty("options")]
        public TimetableWithAbsencesOptions Options { get; }

        public GetTimetableWithAbsencesCommand(int startDate, int endDate,
            List<string> students = null,
            bool includeFormerlyActiveStudents = false,
            bool includeExtraProperties = false)
        {
            Options = new TimetableWithAbsencesOptions(startDate, endDate,
                students, includeFormerlyActiveStudents, includeExtraProperties);
        }

        public sealed class TimetableWithAbsencesOptions
        {
            [JsonProperty("startDate")]
            public int StartDate { get; }

            [JsonProperty("endDate")]
            public int EndDate { get; }

            [JsonProperty("students", NullValueHandling = NullValueHandling.Ignore)]
            public List<string> Students { get; }

            [JsonProperty("includeFormerlyActiveStudents")]
            public bool IncludeFormerlyActiveStudents { get; }

            [JsonProperty("includeExtraProperties")]
            public bool IncludeExtraProperties { get; }

            public TimetableWithAbsencesOptions(int startDate, int endDate,
                List<string> students, bool includeFormerlyActiveStudents, bool includeExtraProperties)
            {
                StartDate = startDate;
                EndDate = endDate;
                Students = students;
                IncludeFormerlyActiveStudents = includeFormerlyActiveStudents;
                IncludeExtraProperties = includeExtraProperties;
            }
        }
    }
}
