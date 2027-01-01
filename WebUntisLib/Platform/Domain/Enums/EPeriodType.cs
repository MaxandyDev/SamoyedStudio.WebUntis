namespace WebUntis.Platform.Domain.Enums
{
    /// <summary>Kind of a period.</summary>
    public enum EPeriodType
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>Normal lesson.</summary>
        NormalTeachingPeriod,

        /// <summary>Additional period.</summary>
        AdditionalPeriod,

        /// <summary>Stand-by for substitutions.</summary>
        StandByPeriod,

        /// <summary>Office hour.</summary>
        OfficeHour,

        /// <summary>Exam.</summary>
        Exam,

        /// <summary>Break supervision.</summary>
        BreakSupervision,

        /// <summary>Event.</summary>
        Event,

        /// <summary>Meeting.</summary>
        Meeting
    }
}
