namespace WebUntis.JsonRpc.Domain.Enums
{
    /// <summary>Status code of a timetable period. Empty/omitted means regular.</summary>
    public enum EPeriodCode
    {
        /// <summary>Takes place as planned.</summary>
        Regular = 0,

        /// <summary>Cancelled.</summary>
        Cancelled = 1,

        /// <summary>Changed, e.g. a substitution or an additional period.</summary>
        Irregular = 2
    }
}
