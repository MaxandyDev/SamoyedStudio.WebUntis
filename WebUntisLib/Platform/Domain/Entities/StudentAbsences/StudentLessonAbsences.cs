namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Absences of a student per lesson.</summary>
    public sealed class StudentLessonAbsences
    {
        /// <summary>Internal id of the student.</summary>
        public long StudentId { get; init; }

        /// <summary>Lessons.</summary>
        public IReadOnlyList<LessonAbsenceTotals> Lessons { get; init; } = Array.Empty<LessonAbsenceTotals>();
    }
}
