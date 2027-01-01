using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Absence of a student.</summary>
    public sealed class StudentAbsence
    {
        /// <summary>Internal id of the student.</summary>
        public long StudentId { get; init; }

        /// <summary>Start.</summary>
        public DateTime Start { get; init; }

        /// <summary>End.</summary>
        public DateTime End { get; init; }

        /// <summary>Times during the absence at which the student was present.</summary>
        public IReadOnlyList<TimeRange> Interruptions { get; init; } = Array.Empty<TimeRange>();
    }
}
