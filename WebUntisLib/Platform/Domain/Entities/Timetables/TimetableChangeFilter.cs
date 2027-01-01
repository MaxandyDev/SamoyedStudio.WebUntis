namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Restriction to changed periods.</summary>
    public sealed class TimetableChangeFilter
    {
        /// <summary>Only periods that were changed after this time.</summary>
        public DateTimeOffset? DateLastModifiedAfter { get; init; }

        /// <summary>Latest change of the returned periods.</summary>
        public DateTimeOffset? DateLastModifiedUntil { get; init; }
    }
}
