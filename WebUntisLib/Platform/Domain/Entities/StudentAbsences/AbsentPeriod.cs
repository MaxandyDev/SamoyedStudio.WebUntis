using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Absence in a single period.</summary>
    public sealed class AbsentPeriod
    {
        /// <summary>Start. The kind is UTC if the server marks the time as UTC.</summary>
        public DateTime Start { get; init; }

        /// <summary>End. The kind is UTC if the server marks the time as UTC.</summary>
        public DateTime End { get; init; }

        /// <summary>Number of missed minutes.</summary>
        public int Minutes { get; init; }

        /// <summary>Name of the subject.</summary>
        public string? SubjectName { get; init; }

        /// <summary>Excuse status as configured at the school.</summary>
        public string? Status { get; init; }

        /// <summary>Absence or late arrival.</summary>
        public EAbsenceType Type { get; init; }
    }
}
