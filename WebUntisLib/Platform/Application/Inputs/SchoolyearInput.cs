namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>School year of a class. One of the values is required.</summary>
    public sealed record SchoolyearInput
    {
        /// <summary>Internal id of the school year.</summary>
        public long? Id { get; init; }

        /// <summary>Any day in the school year.</summary>
        public DateOnly? ReferenceDate { get; init; }
    }
}
