using System;
using System.Collections.Generic;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Period of a student together with absence information.</summary>
    public sealed class PeriodWithAbsence
    {
        /// <summary>Date of the period.</summary>
        public DateTime Date { get; }

        /// <summary>Start time.</summary>
        public TimeSpan StartTime { get; }

        /// <summary>End time.</summary>
        public TimeSpan EndTime { get; }

        /// <summary>External key of the student.</summary>
        public string StudentId { get; }

        /// <summary>External key of the subject.</summary>
        public string SubjectId { get; }

        /// <summary>External keys of the teachers.</summary>
        public IReadOnlyList<string> TeacherIds { get; }

        /// <summary>Name of the student group.</summary>
        public string StudentGroup { get; }

        /// <summary>"irregular", or null for a regular period.</summary>
        public string Status { get; }

        /// <summary>Reason of the absence, or null.</summary>
        public string AbsenceReason { get; }

        /// <summary>Minutes the student was absent, or null.</summary>
        public int? AbsentTime { get; }

        /// <summary>Excuse status, or null.</summary>
        public string ExcuseStatus { get; }

        /// <summary>External key of the user who checked the absences, or null.</summary>
        public string User { get; }

        /// <summary>true if the absences of this period were checked.</summary>
        public bool Checked { get; }

        /// <summary>true if the "notify" option is set for the absence reason. Only used in Norway and Sweden.</summary>
        public bool? Invalid { get; }

        // Extra properties (only present when includeExtraProperties = true)
        /// <summary>true if the absence reason counts. Null without an absence. Requires <c>includeExtraProperties</c>.</summary>
        public bool? Counts { get; }

        /// <summary>true if the absence is excused. Null without an absence. Requires <c>includeExtraProperties</c>.</summary>
        public bool? Excused { get; }

        /// <summary>Internal id of the absence. Null without an absence. Requires <c>includeExtraProperties</c>.</summary>
        public long? AbsenceId { get; }

        /// <summary>External key of the student group. Can be empty. Requires <c>includeExtraProperties</c>.</summary>
        public string StudentGroupExternKey { get; }

        /// <summary>Internal id of the period. Requires <c>includeExtraProperties</c>.</summary>
        public long? PeriodId { get; }

        /// <summary>true if the period was held online. Requires <c>includeExtraProperties</c>.</summary>
        public bool? Online { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public PeriodWithAbsence(DateTime date, TimeSpan startTime, TimeSpan endTime,
            string studentId, string subjectId, IReadOnlyList<string> teacherIds,
            string studentGroup, string status, string absenceReason, int? absentTime,
            string excuseStatus, string user, bool @checked, bool? invalid,
            bool? counts, bool? excused, long? absenceId, string studentGroupExternKey,
            long? periodId, bool? online)
        {
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            StudentId = studentId;
            SubjectId = subjectId;
            TeacherIds = teacherIds ?? new List<string>();
            StudentGroup = studentGroup;
            Status = status;
            AbsenceReason = absenceReason;
            AbsentTime = absentTime;
            ExcuseStatus = excuseStatus;
            User = user;
            Checked = @checked;
            Invalid = invalid;
            Counts = counts;
            Excused = excused;
            AbsenceId = absenceId;
            StudentGroupExternKey = studentGroupExternKey;
            PeriodId = periodId;
            Online = online;
        }
    }
}
