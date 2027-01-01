namespace WebUntis.Platform.Domain.Entities.Teachers
{
    /// <summary>Target hours per week of a teacher.</summary>
    public sealed record TargetHours
    {
        /// <summary>Hours per week, 0 to 168.</summary>
        public decimal Hours { get; init; }

        /// <summary>First day, or null.</summary>
        public DateOnly? From { get; init; }

        /// <summary>Last day, or null.</summary>
        public DateOnly? To { get; init; }
    }
}
