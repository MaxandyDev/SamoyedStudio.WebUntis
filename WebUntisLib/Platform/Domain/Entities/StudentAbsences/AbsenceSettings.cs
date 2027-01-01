namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Settings of the class register that the calculation is based on.</summary>
    public sealed class AbsenceSettings
    {
        /// <summary>Limit from which a period counts as missed.</summary>
        public AbsenceThreshold? MissedPeriodCountsFrom { get; init; }

        /// <summary>Limit from which a day counts as missed.</summary>
        public AbsenceThreshold? DayOfAbsenceCountsFrom { get; init; }
    }
}
