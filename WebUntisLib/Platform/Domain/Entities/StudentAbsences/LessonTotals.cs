namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Periods of a lesson.</summary>
    public sealed class LessonTotals
    {
        /// <summary>Internal id of the lesson.</summary>
        public long LessonId { get; init; }

        /// <summary>Internal id of the subject, or null.</summary>
        public long? SubjectId { get; init; }

        /// <summary>Name of the subject.</summary>
        public string? SubjectName { get; init; }

        /// <summary>All periods of the lesson.</summary>
        public PeriodTotals PeriodsTotal { get; init; } = new();
    }
}
