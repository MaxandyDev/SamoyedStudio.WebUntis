namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Kind of element that a timetable was requested for.</summary>
    public enum EFilterResourceType
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>School class.</summary>
        Class,

        /// <summary>Room.</summary>
        Room,

        /// <summary>Student.</summary>
        Student,

        /// <summary>Teacher.</summary>
        Teacher,

        /// <summary>Lesson.</summary>
        Lesson,

        /// <summary>Period.</summary>
        Period
    }
}
