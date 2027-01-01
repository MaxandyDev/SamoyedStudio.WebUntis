using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.Lessons
{
    /// <summary>Student of a lesson.</summary>
    public sealed class LessonStudent : LessonPerson
    {
        /// <summary>Days on which the student takes part in the lesson.</summary>
        public IReadOnlyList<DateRange> Assignments { get; init; } = Array.Empty<DateRange>();
    }
}
