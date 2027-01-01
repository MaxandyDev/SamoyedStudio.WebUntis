using System;

namespace WebUntis.JsonRpc.Infrastructure.Protocol.Mappers
{
    /// <summary>Converts the numeric date and time formats of the API.</summary>
    internal static class ApiDateTimeParser
    {
        /// <summary>Format YYYYMMDD, e.g. 20110117 -> 2011-01-17.</summary>
        public static DateTime ParseDate(int rawDate)
        {
            int year = rawDate / 10000;
            int month = rawDate / 100 % 100;
            int day = rawDate % 100;

            if (year < 1 || year > 9999 || month < 1 || month > 12
                || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                throw new FormatException($"'{rawDate}' is not a valid date in the format YYYYMMDD.");
            }

            return new DateTime(year, month, day);
        }

        /// <summary>Format HHMM without leading zeros, e.g. 800 -> 08:00. 2400 marks the end of the day.</summary>
        public static TimeSpan ParseTime(int rawTime)
        {
            int hours = rawTime / 100;
            int minutes = rawTime % 100;

            if (rawTime < 0 || rawTime > 2400 || minutes > 59)
                throw new FormatException($"'{rawTime}' is not a valid time in the format HHMM.");

            return new TimeSpan(hours, minutes, 0);
        }
    }
}
