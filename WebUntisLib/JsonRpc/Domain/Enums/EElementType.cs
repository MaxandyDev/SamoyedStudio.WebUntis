using WebUntis.JsonRpc.Domain.Entities;

namespace WebUntis.JsonRpc.Domain.Enums
{
    /// <summary>Element type for timetable requests. Values match WebUntis API specification.</summary>
    public enum EElementType
    {
        /// <summary>School class.</summary>
        Klasse = 1,

        /// <summary>Teacher.</summary>
        Teacher = 2,

        /// <summary>Subject.</summary>
        Subject = 3,

        /// <summary>Room.</summary>
        Room = 4,

        /// <summary>Student.</summary>
        Student = 5
    }
}
