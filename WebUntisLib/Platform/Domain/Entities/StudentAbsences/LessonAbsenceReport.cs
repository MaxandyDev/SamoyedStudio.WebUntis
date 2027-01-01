namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Absences in relation to the lessons.</summary>
    public sealed class LessonAbsenceReport
    {
        /// <summary>Start of the evaluated period of time.</summary>
        public DateTime? Start { get; init; }

        /// <summary>End of the evaluated period of time.</summary>
        public DateTime? End { get; init; }

        /// <summary>Shows whether only counting absences are included.</summary>
        public bool CountingOnly { get; init; }

        /// <summary>Lessons.</summary>
        public IReadOnlyList<LessonTotals> Lessons { get; init; } = Array.Empty<LessonTotals>();

        /// <summary>Absences of the students.</summary>
        public IReadOnlyList<StudentLessonAbsences> Students { get; init; } = Array.Empty<StudentLessonAbsences>();
    }
}
