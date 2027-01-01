using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Domain.Entities.StudentAbsences
{
    /// <summary>Limit from which an absence counts.</summary>
    public sealed class AbsenceThreshold
    {
        /// <summary>Value.</summary>
        public int Value { get; init; }

        /// <summary>Unit of the value.</summary>
        public EThresholdUnit Unit { get; init; }
    }
}
