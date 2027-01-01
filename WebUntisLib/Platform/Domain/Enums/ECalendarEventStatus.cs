namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>State of an event.</summary>
    public enum ECalendarEventStatus
    {
        /// <summary>This value is not permitted.</summary>
        Unknown,

        /// <summary>Takes place.</summary>
        Confirmed,

        /// <summary>Is not certain yet.</summary>
        Tentative
    }
}
