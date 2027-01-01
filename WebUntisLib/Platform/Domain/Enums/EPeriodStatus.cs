namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>State of a period compared with the base timetable.</summary>
    public enum EPeriodStatus
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Takes place as planned.</summary>
        Regular,

        /// <summary>Does not take place.</summary>
        Cancelled,

        /// <summary>Is not part of the base timetable.</summary>
        Additional,

        /// <summary>Takes place with changes, e.g. with another teacher.</summary>
        Changed
    }
}
