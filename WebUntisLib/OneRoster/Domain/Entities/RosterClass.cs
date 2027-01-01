using WebUntis.OneRoster.Domain.Enums;

namespace WebUntis.OneRoster.Domain.Entities
{
    /// <summary>
    /// OneRoster class. This is a WebUntis lesson (Unterricht), e.g. "Biology with Mr. Smith", and not a school class
    /// such as "9A". The participating school classes are part of <see cref="OneRosterEntity.Metadata"/>.
    /// </summary>
    public sealed class RosterClass : OneRosterEntity
    {
        /// <summary>Title of the lesson.</summary>
        public string? Title { get; init; }

        /// <summary>Code of the lesson, or null.</summary>
        public string? ClassCode { get; init; }

        /// <summary>Kind of the class.</summary>
        public EClassType ClassType { get; init; }

        /// <summary>Location, or null.</summary>
        public string? Location { get; init; }

        /// <summary>Grades.</summary>
        public IReadOnlyList<string> Grades { get; init; } = Array.Empty<string>();

        /// <summary>Subjects.</summary>
        public IReadOnlyList<string> Subjects { get; init; } = Array.Empty<string>();

        /// <summary>Codes of the subjects.</summary>
        public IReadOnlyList<string> SubjectCodes { get; init; } = Array.Empty<string>();

        /// <summary>Periods in the timetable.</summary>
        public IReadOnlyList<string> Periods { get; init; } = Array.Empty<string>();

        /// <summary>Course, or null. WebUntis does not offer a list of courses.</summary>
        public EntityReference? Course { get; init; }

        /// <summary>School, or null.</summary>
        public EntityReference? School { get; init; }

        /// <summary>School years in which the lesson takes place.</summary>
        public IReadOnlyList<EntityReference> Terms { get; init; } = Array.Empty<EntityReference>();
    }
}
