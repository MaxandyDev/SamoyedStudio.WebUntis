namespace WebUntis.Platform.Domain.Entities.Common
{
    /// <summary>Range of days.</summary>
    public sealed class DateRange
    {
        /// <summary>First day.</summary>
        public DateOnly? Start { get; init; }

        /// <summary>Last day.</summary>
        public DateOnly? End { get; init; }
    }
}
