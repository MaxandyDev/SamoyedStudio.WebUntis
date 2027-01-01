using System.Globalization;

namespace WebUntis.Common.Application.Requests
{
    /// <summary>Converts values to the text format that the APIs expect in query parameters.</summary>
    internal static class ApiFormat
    {
        private const string TimeFormat = "yyyy-MM-dd'T'HH:mm:ss";

        /// <summary>Time in the time zone of the school. The time is used as it is.</summary>
        public static string? Local(DateTime? time) => time?.ToString(TimeFormat, CultureInfo.InvariantCulture);

        /// <summary>Point in time as UTC without a time zone, as in the examples of Untis.</summary>
        public static string? Utc(DateTimeOffset? time) => time?.UtcDateTime.ToString(TimeFormat, CultureInfo.InvariantCulture);

        public static string? Date(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static string Number(long number) => number.ToString(CultureInfo.InvariantCulture);

        /// <summary>true is sent, false is the default value of the APIs and is omitted.</summary>
        public static string? Flag(bool value) => value ? "true" : null;
    }
}
