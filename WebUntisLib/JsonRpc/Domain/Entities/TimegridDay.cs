using System;
using System.Collections.Generic;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Time grid of one weekday.</summary>
    public sealed class TimegridDay
    {
        /// <summary>Day number: 1 = Sunday, 2 = Monday, ..., 7 = Saturday.</summary>
        public int Day { get; }

        /// <summary>Lesson times of the day.</summary>
        public IReadOnlyList<TimeUnit> TimeUnits { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public TimegridDay(int day, IReadOnlyList<TimeUnit> timeUnits)
        {
            Day = day;
            TimeUnits = timeUnits ?? new List<TimeUnit>();
        }
    }

    /// <summary>Start and end of one lesson in the time grid.</summary>
    public sealed class TimeUnit
    {
        /// <summary>Start time.</summary>
        public TimeSpan StartTime { get; }

        /// <summary>End time.</summary>
        public TimeSpan EndTime { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public TimeUnit(TimeSpan startTime, TimeSpan endTime)
        {
            StartTime = startTime;
            EndTime = endTime;
        }
    }
}
