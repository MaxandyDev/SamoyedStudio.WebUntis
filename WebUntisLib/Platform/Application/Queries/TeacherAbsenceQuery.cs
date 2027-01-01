using WebUntis.Common.Application.Requests;

namespace WebUntis.Platform.Application.Queries
{
    /// <summary>Selection of absences of teachers. All values are optional and can be combined.</summary>
    public sealed record TeacherAbsenceQuery
    {
        /// <summary>First day.</summary>
        public DateOnly? Start { get; init; }

        /// <summary>Last day.</summary>
        public DateOnly? End { get; init; }

        /// <summary>Only absences that were changed after this time.</summary>
        public DateTimeOffset? ChangedAfter { get; init; }

        /// <summary>Only absences of the teacher with this internal id.</summary>
        public long? TeacherId { get; init; }

        /// <summary>Only absences with this reason (internal id).</summary>
        public long? ReasonId { get; init; }

        /// <summary>true also returns deleted absences.</summary>
        public bool IncludeDeleted { get; init; }

        internal ApiRequest AddTo(ApiRequest request) => request
            .With("start", ApiFormat.Date(Start))
            .With("end", ApiFormat.Date(End))
            .With("dateLastModifiedAfter", ApiFormat.Utc(ChangedAfter))
            .With("teacherId", TeacherId is { } teacher ? ApiFormat.Number(teacher) : null)
            .With("reasonId", ReasonId is { } reason ? ApiFormat.Number(reason) : null)
            .With("includeDeleted", ApiFormat.Flag(IncludeDeleted));
    }
}
