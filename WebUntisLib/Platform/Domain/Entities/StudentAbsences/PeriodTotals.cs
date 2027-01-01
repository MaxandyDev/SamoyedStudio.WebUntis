namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Number and duration of periods.</summary>
    public sealed class PeriodTotals
    {
        /// <summary>Number of periods.</summary>
        public int Count { get; init; }

        /// <summary>Duration in minutes.</summary>
        public int Minutes { get; init; }
    }
}
