namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>Timetable. The periods only contain ids. <see cref="TimetableMasterData"/> contains the names, e.g.
    /// <c>timetable.MasterData.GetTeachers(period)</c>.
    ///</summary>
    public sealed class Timetable
    {
        /// <summary>Version of the data format.</summary>
        public string? Version { get; init; }

        /// <summary>Information about the request and the school year.</summary>
        public TimetableHeader HeaderData { get; init; } = new();

        /// <summary>Names of all elements that occur in the periods.</summary>
        public TimetableMasterData MasterData { get; init; } = new();

        /// <summary>Periods and time grids.</summary>
        public TimetableData TimetableData { get; init; } = new();

        /// <summary>All periods. Short form of <c>TimetableData.Periods</c>.</summary>
        public IReadOnlyList<Period> Periods => TimetableData.Periods;
    }
}
