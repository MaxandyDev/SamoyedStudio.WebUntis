namespace WebUntis.Platform.Domain.Entities.Common
{
    /// <summary>Period of time.</summary>
    public sealed class TimeRange
    {
        /// <summary>Start.</summary>
        public DateTime Start { get; init; }

        /// <summary>End.</summary>
        public DateTime End { get; init; }
    }
}
