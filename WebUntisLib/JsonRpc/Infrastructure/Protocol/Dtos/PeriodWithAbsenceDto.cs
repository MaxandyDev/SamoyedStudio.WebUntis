using System.Collections.Generic;
using Newtonsoft.Json;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Dtos
{
    /// <summary>Wrapper object returned by getTimetableWithAbsences.</summary>
    internal sealed class TimetableWithAbsencesResultDto
    {
        [JsonProperty("periodsWithAbsences")]
        public List<PeriodWithAbsenceDto> PeriodsWithAbsences { get; set; }
    }

    internal sealed class PeriodWithAbsenceDto
    {
        [JsonProperty("date")]
        public int Date { get; set; }

        [JsonProperty("startTime")]
        public int StartTime { get; set; }

        [JsonProperty("endTime")]
        public int EndTime { get; set; }

        [JsonProperty("studentId")]
        public string StudentId { get; set; }

        [JsonProperty("subjectId")]
        public string SubjectId { get; set; }

        [JsonProperty("teacherIds")]
        public List<string> TeacherIds { get; set; }

        [JsonProperty("studentGroup")]
        public string StudentGroup { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("absenceReason")]
        public string AbsenceReason { get; set; }

        [JsonProperty("absentTime")]
        public int? AbsentTime { get; set; }

        [JsonProperty("excuseStatus")]
        public string ExcuseStatus { get; set; }

        [JsonProperty("user")]
        public string User { get; set; }

        [JsonProperty("checked")]
        public bool Checked { get; set; }

        [JsonProperty("invalid")]
        public bool? Invalid { get; set; }

        // Optional extra properties (only when includeExtraProperties = true)

        [JsonProperty("counts")]
        public bool? Counts { get; set; }

        [JsonProperty("excused")]
        public bool? Excused { get; set; }

        [JsonProperty("absenceId")]
        public long? AbsenceId { get; set; }

        [JsonProperty("studentGroupExternKey")]
        public string StudentGroupExternKey { get; set; }

        [JsonProperty("periodId")]
        public long? PeriodId { get; set; }

        [JsonProperty("online")]
        public bool? Online { get; set; }
    }
}
