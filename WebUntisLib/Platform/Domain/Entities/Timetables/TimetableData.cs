namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Periods and time grids.</summary>
    public sealed class TimetableData
    {
        /// <summary>Time grids of the periods.</summary>
        public IReadOnlyList<TimeGrid> TimeGrids { get; init; } = Array.Empty<TimeGrid>();

        /// <summary>Periods.</summary>
        public IReadOnlyList<Period> Periods { get; init; } = Array.Empty<Period>();
    }
}
