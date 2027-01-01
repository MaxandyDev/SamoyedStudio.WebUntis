namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>State of a teacher, room or other element of a period.</summary>
    public enum EResourceStatus
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Part of the base timetable. Also used if the server has no information about changes.</summary>
        Regular,

        /// <summary>Was added to the period, e.g. a substitute teacher.</summary>
        Added,

        /// <summary>Was removed from the period, e.g. an absent teacher.</summary>
        Removed
    }
}
