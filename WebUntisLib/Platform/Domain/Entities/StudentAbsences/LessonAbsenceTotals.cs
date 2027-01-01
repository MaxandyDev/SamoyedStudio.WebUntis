namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Absences of a student in a lesson.</summary>
    public sealed class LessonAbsenceTotals
    {
        /// <summary>Internal id of the lesson.</summary>
        public long LessonId { get; init; }

        /// <summary>Missed periods.</summary>
        public PeriodTotals AbsentPeriodsTotal { get; init; } = new();

        /// <summary>Excused periods.</summary>
        public PeriodTotals ExcusedPeriodsTotal { get; init; } = new();
    }
}
