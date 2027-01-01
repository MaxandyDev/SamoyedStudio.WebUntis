namespace WebUntis.JsonRpc.Domain.Enums
{
    /// <summary>Type of a timetable period. "ls" (lesson) is the default and is omitted in the API response.</summary>
    public enum ELessonType
    {
        /// <summary>Regular lesson ("ls").</summary>
        Lesson = 0,

        /// <summary>Office hour ("oh").</summary>
        OfficeHour = 1,

        /// <summary>Standby ("sb").</summary>
        Standby = 2,

        /// <summary>Break supervision ("bs").</summary>
        BreakSupervision = 3,

        /// <summary>Examination ("ex").</summary>
        Examination = 4
    }
}
