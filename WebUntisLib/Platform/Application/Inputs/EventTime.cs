namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>Time of an event.</summary>
    public sealed class EventTime
    {
        internal DateOnly StartDate { get; }
        internal DateOnly EndDate { get; }
        internal string? StartTime { get; }
        internal string? EndTime { get; }

        private EventTime(DateOnly startDate, DateOnly endDate, string? startTime, string? endTime)
        {
            StartDate = startDate;
            EndDate = endDate;
            StartTime = startTime;
            EndTime = endTime;
        }

        /// <summary>Event that takes one or several whole days.</summary>
        /// <param name="firstDay">First day.</param>
        /// <param name="lastDay">Last day, or null for a single day.</param>
        /// <returns>The time.</returns>
        /// <exception cref="ArgumentException">The last day is before the first.</exception>
        public static EventTime AllDay(DateOnly firstDay, DateOnly? lastDay = null)
        {
            CheckOrder(firstDay, lastDay ?? firstDay);
            return new EventTime(firstDay, lastDay ?? firstDay, null, null);
        }

        /// <summary>Event with times of day in the local time of the users. Seconds are ignored.</summary>
        /// <param name="start">Start.</param>
        /// <param name="end">End.</param>
        /// <returns>The time.</returns>
        /// <exception cref="ArgumentException">The end is before the start.</exception>
        public static EventTime Local(DateTime start, DateTime end)
        {
            CheckOrder(start, end);
            return new EventTime(DateOnly.FromDateTime(start), DateOnly.FromDateTime(end), Format(start), Format(end));
        }

        /// <summary>Event with exact points in time, independent of time zones. Seconds are ignored.</summary>
        /// <param name="start">Start.</param>
        /// <param name="end">End.</param>
        /// <returns>The time.</returns>
        /// <exception cref="ArgumentException">The end is before the start.</exception>
        public static EventTime Exact(DateTimeOffset start, DateTimeOffset end)
        {
            CheckOrder(start, end);
            DateTime first = start.UtcDateTime, last = end.UtcDateTime;
            return new EventTime(DateOnly.FromDateTime(first), DateOnly.FromDateTime(last), Format(first) + "Z", Format(last) + "Z");
        }

        private static string Format(DateTime time) => time.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);

        private static void CheckOrder<T>(T start, T end) where T : IComparable<T>
        {
            if (end.CompareTo(start) < 0)
                throw new ArgumentException("The end must not be before the start.", nameof(end));
        }
    }
}
