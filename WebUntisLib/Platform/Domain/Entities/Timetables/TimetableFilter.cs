namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Filter that the server applied.</summary>
    public sealed class TimetableFilter
    {
        /// <summary>Start of the period of time.</summary>
        public DateTime? Start { get; init; }

        /// <summary>End of the period of time.</summary>
        public DateTime? End { get; init; }

        /// <summary>Maximum number of periods, 0 for no limit.</summary>
        public int Limit { get; init; }

        /// <summary>Position of the first period, 0 for no paging.</summary>
        public int Offset { get; init; }

        /// <summary>Restriction to changed periods, or null.</summary>
        public TimetableChangeFilter? FilterByChanges { get; init; }

        /// <summary>Restriction to certain elements.</summary>
        public IReadOnlyList<TimetableResourceFilter> FilterByResource { get; init; } = Array.Empty<TimetableResourceFilter>();
    }
}
