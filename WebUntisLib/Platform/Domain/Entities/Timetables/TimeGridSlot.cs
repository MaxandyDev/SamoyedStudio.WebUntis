namespace WebUntis.Platform.Domain.Entities.Timetables
{
    /// <summary>One slot of a time grid, e.g. the first lesson on Monday.</summary>
    public sealed class TimeGridSlot
    {
        /// <summary>Weekday: 1 = Monday, 7 = Sunday.</summary>
        public int Day { get; init; }

        /// <summary>Number of the slot on this day.</summary>
        public int? UnitOfDay { get; init; }

        /// <summary>Start as a number in the format HHMM, e.g. 755 for 7:55.</summary>
        public int Start { get; init; }

        /// <summary>End as a number in the format HHMM.</summary>
        public int End { get; init; }

        /// <summary>Name of the slot, or null.</summary>
        public string? Name { get; init; }

        /// <summary><see cref="Start"/> as time of day.</summary>
        public TimeSpan StartTime => new(Start / 100, Start % 100, 0);

        /// <summary><see cref="End"/> as time of day.</summary>
        public TimeSpan EndTime => new(End / 100, End % 100, 0);
    }
}
