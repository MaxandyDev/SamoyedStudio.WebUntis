using WebUntis.OneRoster.Domain.Enums;

namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>Participation of a student or teacher in a lesson.</summary>
    public sealed class Enrollment : OneRosterEntity
    {
        /// <summary>Student or teacher.</summary>
        public EntityReference? User { get; init; }

        /// <summary>Lesson, see <see cref="RosterClass"/>.</summary>
        public EntityReference? Class { get; init; }

        /// <summary>School.</summary>
        public EntityReference? School { get; init; }

        /// <summary>Role of the user in the lesson.</summary>
        public EUserRole Role { get; init; }

        /// <summary>Shows whether the teacher is the main teacher, or null if the server does not tell.</summary>
        public bool? IsPrimary { get; init; }

        /// <summary>First day of the participation, or null.</summary>
        public DateOnly? BeginDate { get; init; }

        /// <summary>Last day of the participation, or null.</summary>
        public DateOnly? EndDate { get; init; }
    }
}
