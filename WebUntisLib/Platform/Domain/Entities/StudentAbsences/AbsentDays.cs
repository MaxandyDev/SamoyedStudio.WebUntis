namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Missed days.</summary>
    public sealed class AbsentDays
    {
        /// <summary>Number of days.</summary>
        public int Count { get; init; }

        /// <summary>Hours that do not add up to a whole day.</summary>
        public int RemainingHours { get; init; }
    }
}
