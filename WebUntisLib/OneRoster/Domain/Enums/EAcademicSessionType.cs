namespace WebUntis.OneRoster.Domain.Enums
{
    /// <summary>Kind of a period. WebUntis only uses <see cref="SchoolYear"/>.</summary>
    public enum EAcademicSessionType
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>School year.</summary>
        SchoolYear,

        /// <summary>Semester.</summary>
        Semester,

        /// <summary>Term.</summary>
        Term,

        /// <summary>Grading period.</summary>
        GradingPeriod
    }
}
