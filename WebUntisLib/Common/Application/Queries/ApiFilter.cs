using System.Globalization;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Common.Application.Queries
{
    /// <summary>
    /// Filter for list methods. The APIs accept at most two conditions, connected by one AND or one OR.
    /// </summary>
    /// <example>
    /// <code>
    /// var filter = ApiFilter.Where("role", EFilterOperator.Equal, "student")
    ///     .And("familyName", EFilterOperator.Contains, "mann");
    /// </code>
    /// </example>
    public sealed class ApiFilter
    {
        private readonly string _text;
        private readonly bool _isComplete;

        private ApiFilter(string text, bool isComplete)
        {
            _text = text;
            _isComplete = isComplete;
        }

        /// <summary>Creates a filter with one condition.</summary>
        /// <param name="field">Name of the field as used by the API, e.g. "familyName".</param>
        /// <param name="comparison">Comparison.</param>
        /// <param name="value">Value to compare with. It must not contain a single quote, because the API has no way to escape it.</param>
        /// <returns>The filter.</returns>
        /// <exception cref="ArgumentException">The field is empty or the value contains a single quote.</exception>
        public static ApiFilter Where(string field, EFilterOperator comparison, string value)
            => new(Condition(field, comparison, value), false);

        /// <summary>Creates a filter for entries that were changed after a point in time.</summary>
        /// <param name="time">Point in time.</param>
        /// <returns>The filter.</returns>
        public static ApiFilter ChangedAfter(DateTimeOffset time)
            => Where("dateLastModified", EFilterOperator.Greater,
                time.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));

        /// <summary>Uses a filter text in the syntax of the API without any check.</summary>
        /// <param name="text">Filter text, e.g. "schoolyearId=123".</param>
        /// <returns>The filter.</returns>
        public static ApiFilter Raw(string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);
            return new ApiFilter(text, true);
        }

        /// <summary>Adds a condition. Both conditions must match.</summary>
        /// <param name="field">Name of the field.</param>
        /// <param name="comparison">Comparison.</param>
        /// <param name="value">Value to compare with.</param>
        /// <returns>A new filter with both conditions.</returns>
        /// <exception cref="InvalidOperationException">The filter already has two conditions.</exception>
        public ApiFilter And(string field, EFilterOperator comparison, string value) => Combine("AND", field, comparison, value);

        /// <summary>Adds a condition. At least one of both conditions must match.</summary>
        /// <param name="field">Name of the field.</param>
        /// <param name="comparison">Comparison.</param>
        /// <param name="value">Value to compare with.</param>
        /// <returns>A new filter with both conditions.</returns>
        /// <exception cref="InvalidOperationException">The filter already has two conditions.</exception>
        public ApiFilter Or(string field, EFilterOperator comparison, string value) => Combine("OR", field, comparison, value);

        /// <summary>Returns the filter in the syntax of the API.</summary>
        /// <returns>The filter text.</returns>
        public override string ToString() => _text;

        private ApiFilter Combine(string keyword, string field, EFilterOperator comparison, string value)
        {
            if (_isComplete)
                throw new InvalidOperationException("The APIs accept at most two conditions. Apply further conditions to the result.");

            return new ApiFilter($"{_text} {keyword} {Condition(field, comparison, value)}", true);
        }

        private static string Condition(string field, EFilterOperator comparison, string value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(field);
            ArgumentNullException.ThrowIfNull(value);

            if (value.Contains('\''))
                throw new ArgumentException("The value must not contain a single quote.", nameof(value));

            string symbol = comparison switch
            {
                EFilterOperator.Equal => "=",
                EFilterOperator.NotEqual => "!=",
                EFilterOperator.Greater => ">",
                EFilterOperator.GreaterOrEqual => ">=",
                EFilterOperator.Less => "<",
                EFilterOperator.LessOrEqual => "<=",
                EFilterOperator.Contains => "~",
                _ => throw new ArgumentOutOfRangeException(nameof(comparison))
            };

            return $"{field}{symbol}'{value}'";
        }
    }
}
