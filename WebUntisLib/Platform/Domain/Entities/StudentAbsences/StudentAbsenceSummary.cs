namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Totals and single absences of a student.</summary>
    public sealed class StudentAbsenceSummary
    {
        /// <summary>Internal id of the student.</summary>
        public long StudentId { get; init; }

        /// <summary>External id of the student, or null.</summary>
        public string? StudentExternKey { get; init; }

        /// <summary>All absences.</summary>
        public AbsenceTotals Totals { get; init; } = new();

        /// <summary>Excused absences.</summary>
        public AbsenceTotals ExcusedTotals { get; init; } = new();

        /// <summary>Unexcused absences.</summary>
        public AbsenceTotals UnexcusedTotals { get; init; } = new();

        /// <summary>Single absences.</summary>
        public IReadOnlyList<AbsentPeriod> AbsenceTimes { get; init; } = Array.Empty<AbsentPeriod>();
    }
}
