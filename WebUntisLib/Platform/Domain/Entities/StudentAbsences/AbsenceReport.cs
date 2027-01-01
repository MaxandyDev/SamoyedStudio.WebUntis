namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Totals and single absences of several students.</summary>
    public sealed class AbsenceReport
    {
        /// <summary>Settings of the class register, or null.</summary>
        public AbsenceSettings? Settings { get; init; }

        /// <summary>Students.</summary>
        public IReadOnlyList<StudentAbsenceSummary> Students { get; init; } = Array.Empty<StudentAbsenceSummary>();
    }
}
