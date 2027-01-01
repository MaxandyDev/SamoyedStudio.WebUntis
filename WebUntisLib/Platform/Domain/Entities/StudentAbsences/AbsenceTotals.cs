namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Totals of absences. The settings of the class register determine how they are counted.</summary>
    public sealed class AbsenceTotals
    {
        /// <summary>Missed days.</summary>
        public AbsentDays Days { get; init; } = new();

        /// <summary>Number of missed hours.</summary>
        public int Hours { get; init; }

        /// <summary>Number of late arrivals.</summary>
        public int Delays { get; init; }
    }
}
