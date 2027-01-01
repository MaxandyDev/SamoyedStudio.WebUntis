namespace WebUntis.OneRoster.Domain.Enums
{
    /// <summary>Kind of a OneRoster class.</summary>
    public enum EClassType
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Organizational group.</summary>
        Homeroom,

        /// <summary>Lesson with a place in the timetable.</summary>
        Scheduled
    }
}
